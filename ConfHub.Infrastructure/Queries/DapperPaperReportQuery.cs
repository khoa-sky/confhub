using System.Data;
using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Domain.Enums;
using ConfHub.Infrastructure.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace ConfHub.Infrastructure.Queries;

/// <summary>
/// [THÀNH VIÊN 5 - BLIND REVIEW &amp; DAPPER REPORT] Truy vấn báo cáo tổng hợp hội nghị bằng Dapper
/// sử dụng câu lệnh SQL thuần có LEFT JOIN, GROUP BY và tham số hóa chống SQL Injection (Chương 4.2).
/// </summary>
public sealed class DapperPaperReportQuery(ConfHubDbContext db) : IPaperReportQuery
{
    private const string ReportSql = """
        SELECT p."Id" AS "PaperId",
               p."Title" AS "Title",
               c."Acronym" AS "ConferenceAcronym",
               p."AuthorAffiliation" AS "AuthorAffiliation",
               p."Status" AS "Status",
               COUNT(DISTINCT a."Id") AS "AssignedReviewers",
               COUNT(DISTINCT r."Id") AS "CompletedReviews",
               COALESCE(AVG(CAST(r."Score" AS DOUBLE PRECISION)), 0.0) AS "AverageScore"
        FROM papers p
        JOIN conferences c ON c."Id" = p."ConferenceId"
        LEFT JOIN review_assignments a ON a."PaperId" = p."Id" AND a."Status" <> 'Declined'
        LEFT JOIN reviews r ON r."PaperId" = p."Id"
        GROUP BY p."Id", p."Title", c."Acronym", p."AuthorAffiliation", p."Status"
        HAVING COUNT(DISTINCT r."Id") >= @minCompletedReviews
        ORDER BY "CompletedReviews" DESC, "AverageScore" DESC;
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<PaperReportRow>> GetPaperReviewSummaryAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        if (minCompletedReviews < 0)
            minCompletedReviews = 0;

        var providerName = db.Database.ProviderName;
        if (providerName is not null &&
            providerName.Contains("Npgsql", StringComparison.OrdinalIgnoreCase))
        {
            return await ExecuteDapperQueryAsync(minCompletedReviews, ct);
        }

        return await ExecuteLinqFallbackAsync(minCompletedReviews, ct);
    }

    private async Task<IReadOnlyList<PaperReportRow>> ExecuteDapperQueryAsync(
        int minCompletedReviews,
        CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync(ct);

        try
        {
            var command = new CommandDefinition(
                ReportSql,
                new { minCompletedReviews },
                cancellationToken: ct);

            var rows = await connection.QueryAsync<PaperReportRow>(command);
            return rows.ToList();
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }
    }

    private async Task<IReadOnlyList<PaperReportRow>> ExecuteLinqFallbackAsync(
        int minCompletedReviews,
        CancellationToken ct)
    {
        var paperRows = await (
            from p in db.Papers.AsNoTracking()
            join c in db.Conferences.AsNoTracking() on p.ConferenceId equals c.Id
            select new
            {
                PaperId = p.Id,
                p.Title,
                ConferenceAcronym = c.Acronym,
                p.AuthorAffiliation,
                p.Status
            }).ToListAsync(ct);

        var assignmentCounts = await db.ReviewAssignments
            .AsNoTracking()
            .Where(a => a.Status != InvitationStatus.Declined)
            .GroupBy(a => a.PaperId)
            .Select(g => new { PaperId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PaperId, x => x.Count, ct);

        var reviewStats = await db.Reviews
            .AsNoTracking()
            .GroupBy(r => r.PaperId)
            .Select(g => new
            {
                PaperId = g.Key,
                Count = g.Count(),
                AverageScore = g.Average(r => (double)r.Score)
            })
            .ToDictionaryAsync(x => x.PaperId, x => (x.Count, x.AverageScore), ct);

        return paperRows
            .Select(p =>
            {
                var completedReviews = reviewStats.TryGetValue(p.PaperId, out var stats) ? stats.Count : 0;
                var averageScore = reviewStats.TryGetValue(p.PaperId, out var avg) ? avg.AverageScore : 0.0;

                return new PaperReportRow(
                    p.PaperId,
                    p.Title,
                    p.ConferenceAcronym,
                    p.AuthorAffiliation,
                    p.Status.ToString(),
                    assignmentCounts.TryGetValue(p.PaperId, out var assigned) ? assigned : 0,
                    completedReviews,
                    averageScore);
            })
            .Where(row => row.CompletedReviews >= minCompletedReviews)
            .OrderByDescending(row => row.CompletedReviews)
            .ThenByDescending(row => row.AverageScore)
            .ToList();
    }
}
