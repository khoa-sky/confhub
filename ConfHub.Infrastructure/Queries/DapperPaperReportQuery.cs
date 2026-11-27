using ConfHub.Application.DTOs;
using ConfHub.Application.Interfaces;
using ConfHub.Infrastructure.Data;

namespace ConfHub.Infrastructure.Queries;

/// <summary>
/// [THÀNH VIÊN 5 - BLIND REVIEW &amp; DAPPER REPORT] Truy vấn báo cáo tổng hợp hội nghị bằng Dapper
/// sử dụng câu lệnh SQL thuần có LEFT JOIN, GROUP BY và tham số hóa chống SQL Injection (Chương 4.2).
/// </summary>
public sealed class DapperPaperReportQuery(ConfHubDbContext db) : IPaperReportQuery
{
    // Gợi ý câu SQL chuẩn cho Thành viên 5:
    // SELECT p."Id" AS "PaperId", p."Title", c."Acronym" AS "ConferenceAcronym",
    //        p."AuthorAffiliation", p."Status",
    //        COUNT(DISTINCT a."Id") AS "AssignedReviewers",
    //        COUNT(DISTINCT r."Id") AS "CompletedReviews",
    //        COALESCE(AVG(CAST(r."Score" AS DOUBLE PRECISION)), 0.0) AS "AverageScore"
    // FROM papers p
    // JOIN conferences c ON c."Id" = p."ConferenceId"
    // LEFT JOIN review_assignments a ON a."PaperId" = p."Id" AND a."Status" <> 'Declined'
    // LEFT JOIN reviews r ON r."PaperId" = p."Id"
    // GROUP BY p."Id", p."Title", c."Acronym", p."AuthorAffiliation", p."Status"
    // HAVING COUNT(DISTINCT r."Id") >= @minCompletedReviews
    // ORDER BY "CompletedReviews" DESC, "AverageScore" DESC;

    /// <inheritdoc />
    public Task<IReadOnlyList<PaperReportRow>> GetPaperReviewSummaryAsync(
        int minCompletedReviews = 0,
        CancellationToken ct = default)
    {
        // TODO [Thành viên 5 (feature/m5-review-report-dapper)]:
        // 1. Lấy kết nối từ db.Database.GetDbConnection().
        // 2. Gọi conn.QueryAsync<PaperReportRow>(new CommandDefinition(Sql, new { minCompletedReviews }, cancellationToken: ct)).
        // 3. Tuyệt đối truyền @minCompletedReviews qua object tham số, không nối chuỗi SQL.
        _ = db;
        throw new NotImplementedException("TODO [M5 - Blind Review & Report]: Cài đặt DapperPaperReportQuery.GetPaperReviewSummaryAsync(...)");
    }
}
