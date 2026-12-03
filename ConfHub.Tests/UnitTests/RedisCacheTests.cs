using ConfHub.Application.DTOs;
using ConfHub.Domain.Entities;
using ConfHub.Infrastructure;
using ConfHub.Infrastructure.Data;
using ConfHub.Infrastructure.Queries;
using ConfHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace ConfHub.Tests.UnitTests;

/// <summary>
/// Unit tests for Redis cache-aside. These run WITHOUT a live Redis server.
/// </summary>
public sealed class RedisCacheTests
{
    private static ConfHubDbContext NewInMemoryDb(string name) =>
        new(new DbContextOptionsBuilder<ConfHubDbContext>().UseInMemoryDatabase(name).Options);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RedisCacheService_WhenConfigurationMissing_IsExplicitlyDisabled(string? connectionString)
    {
        // Arrange
        await using var service = new RedisCacheService(connectionString);

        // Act & Assert
        Assert.False(service.IsEnabled());
        Assert.Null(await service.GetAsync<string>("testKey"));
        await service.SetAsync("testKey", "testValue");
        await service.RemoveAsync("testKey");
        await service.InvalidateConferencesAsync();
        await service.InvalidatePaperReportsAsync();
        Assert.Equal(0, await service.GetPaperReportVersionAsync());
        Assert.Null(service.Get<string>("testKey"));
    }

    [Fact]
    public void CacheKeys_AreConsistentAndNamespaced()
    {
        // Arrange
        using var service = new RedisCacheService(string.Empty);

        // Act & Assert
        Assert.Equal("confhub:conferences:all", RedisCacheService.ConferenceAllKey);
        Assert.Equal(RedisCacheService.ConferenceAllKey, EfConferenceRepository.CacheKey);
        Assert.StartsWith("confhub:", RedisCacheService.PaperReportSummaryKeyPrefix);
        Assert.StartsWith("confhub:", RedisCacheService.PaperReportVersionKey);
    }

    [Fact]
    public void PaperReportCacheKey_IncludesMinCompletedReviews_AndVersion()
    {
        // Arrange
        using var service = new RedisCacheService(string.Empty);

        // Act
        var min0 = service.BuildPaperReportCacheKey(0, 0);
        var min2 = service.BuildPaperReportCacheKey(0, 2);
        var nextVersion = service.BuildPaperReportCacheKey(1, 0);

        // Assert
        Assert.Equal("confhub:reports:papers:summary:v0:min0", min0);
        Assert.Equal("confhub:reports:papers:summary:v0:min2", min2);
        Assert.NotEqual(min0, min2);
        Assert.NotEqual(min0, nextVersion);
    }

    [Fact]
    public void Constructors_RetainOptionalCacheParameter()
    {
        // Arrange
        using var db = NewInMemoryDb(nameof(Constructors_RetainOptionalCacheParameter));

        // Act
        var uowWithoutCache = new EfUnitOfWork(db);
        var uowWithNullCache = new EfUnitOfWork(db, null);
        var repoWithoutCache = new EfConferenceRepository(db);
        var repoWithNullCache = new EfConferenceRepository(db, null);
        var queryWithoutCache = new DapperPaperReportQuery(db);
        var queryWithNullCache = new DapperPaperReportQuery(db, null);

        // Assert
        Assert.NotNull(uowWithoutCache);
        Assert.NotNull(uowWithNullCache);
        Assert.NotNull(repoWithoutCache);
        Assert.NotNull(repoWithNullCache);
        Assert.NotNull(queryWithoutCache);
        Assert.NotNull(queryWithNullCache);
    }

    [Fact]
    public async Task EfUnitOfWork_WhenNoTrackedEntityChanged_DoesNotInvalidateCaches()
    {
        // Arrange
        using var db = NewInMemoryDb(nameof(EfUnitOfWork_WhenNoTrackedEntityChanged_DoesNotInvalidateCaches));
        var cache = new Mock<RedisCacheService>(string.Empty);
        var uow = new EfUnitOfWork(db, cache.Object);

        // Act
        await uow.SaveChangesAsync();

        // Assert
        cache.Verify(m => m.InvalidateConferencesAsync(It.IsAny<CancellationToken>()), Times.Never);
        cache.Verify(m => m.InvalidatePaperReportsAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EfUnitOfWork_AfterSuccessfulSave_WhenConferenceChanged_InvalidatesConferenceAndReportCaches()
    {
        // Arrange
        using var db = NewInMemoryDb(nameof(EfUnitOfWork_AfterSuccessfulSave_WhenConferenceChanged_InvalidatesConferenceAndReportCaches));
        var cache = new Mock<RedisCacheService>(string.Empty);
        var uow = new EfUnitOfWork(db, cache.Object);
        db.Conferences.Add(Conference.Create("TEST", "Test Conference", "Test", DateTime.UtcNow.AddYears(1)));

        // Act
        await uow.SaveChangesAsync();

        // Assert
        cache.Verify(m => m.InvalidateConferencesAsync(It.IsAny<CancellationToken>()), Times.Once);
        cache.Verify(m => m.InvalidatePaperReportsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EfUnitOfWork_WhenSaveChangesFails_DoesNotInvalidateCaches()
    {
        // Arrange
        await using var connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ConfHubDbContext>().UseSqlite(connection).Options;
        using var db = new ConfHubDbContext(options);
        db.Database.EnsureCreated();

        var cache = new Mock<RedisCacheService>(string.Empty);
        var uow = new EfUnitOfWork(db, cache.Object);

        var first = Conference.Create("DUP", "First", "Test", DateTime.UtcNow.AddYears(1));
        db.Conferences.Add(first);
        await db.SaveChangesAsync();
        cache.Invocations.Clear();

        var duplicate = Conference.Create("DUP", "Second", "Test", DateTime.UtcNow.AddYears(1));
        db.Conferences.Add(duplicate);

        // Act & Assert
        await Assert.ThrowsAnyAsync<Exception>(() => uow.SaveChangesAsync());
        cache.Verify(m => m.InvalidateConferencesAsync(It.IsAny<CancellationToken>()), Times.Never);
        cache.Verify(m => m.InvalidatePaperReportsAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConferenceRepository_UsesCacheAsidePattern_WhenCacheDisabled_ReadsThrough()
    {
        // Arrange
        using var db = NewInMemoryDb(nameof(ConferenceRepository_UsesCacheAsidePattern_WhenCacheDisabled_ReadsThrough));
        db.Conferences.Add(Conference.Create("TEST", "Test Conference", "Test", DateTime.UtcNow.AddYears(1)));
        await db.SaveChangesAsync();
        var repo = new EfConferenceRepository(db, new RedisCacheService(string.Empty));

        // Act
        var items = await repo.GetAllAsync();

        // Assert
        var conference = Assert.Single(items);
        Assert.Equal("TEST", conference.Acronym);
    }
}

/// <summary>
/// Live Redis integration tests. Opt-in: set CONFHUB_REDIS_LIVE_TESTS=1 (Redis at REDIS_CONNECTION_STRING or localhost:6379).
/// Separated by Category=Integration; the default unit suite runs WITHOUT Redis.
/// </summary>
[Trait("Category", "Integration")]
public sealed class RedisCacheIntegrationTests
{
    private const string LiveEnvVar = "CONFHUB_REDIS_LIVE_TESTS";

    private static bool LiveTestsEnabled =>
        string.Equals(Environment.GetEnvironmentVariable(LiveEnvVar), "1", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Environment.GetEnvironmentVariable(LiveEnvVar), "true", StringComparison.OrdinalIgnoreCase);

    private static string RedisConnection =>
        Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING")
        ?? Environment.GetEnvironmentVariable("ConnectionStrings__Redis")
        ?? "localhost:6379";

    private static ConfHubDbContext NewInMemoryDb(string name) =>
        new(new DbContextOptionsBuilder<ConfHubDbContext>().UseInMemoryDatabase(name).Options);

    [Fact]
    public async Task ConferenceRoundtrip_PreservesId_AndInvalidationClearsPopulatedCache()
    {
        // Arrange
        if (!LiveTestsEnabled) return;

        await using var cache = new RedisCacheService(RedisConnection);
        Assert.True(cache.IsEnabled());

        using var db = NewInMemoryDb(nameof(ConferenceRoundtrip_PreservesId_AndInvalidationClearsPopulatedCache));
        var conference = Conference.Create("RT", "Roundtrip Conference", "desc", DateTime.UtcNow.AddYears(1));
        db.Conferences.Add(conference);
        await db.SaveChangesAsync();
        var originalId = conference.Id;
        var originalCreatedAtUtc = conference.CreatedAtUtc;
        var originalSubmissionDeadlineUtc = conference.SubmissionDeadlineUtc;

        var repo = new EfConferenceRepository(db, cache);
        var uow = new EfUnitOfWork(db, cache);
        var cacheKey = EfConferenceRepository.CacheKey;

        await cache.RemoveAsync(cacheKey);

        // Act - first call populates cache (miss), second call reads populated cache (hit)
        var first = await repo.GetAllAsync();
        var cachedPayload = await cache.GetAsync<List<EfConferenceRepository.ConferenceCacheDto>>(cacheKey);
        var second = await repo.GetAllAsync();

        // Assert - cache is populated, conference Id (and other fields) roundtrip through cache
        Assert.Single(first);
        Assert.NotNull(cachedPayload);
        Assert.Single(cachedPayload!);
        Assert.Equal(originalId, cachedPayload![0].Id);

        var roundtripped = Assert.Single(second);
        Assert.Equal(originalId, roundtripped.Id);
        Assert.Equal(originalCreatedAtUtc, roundtripped.CreatedAtUtc);
        Assert.Equal(originalSubmissionDeadlineUtc, roundtripped.SubmissionDeadlineUtc);
        Assert.Equal("RT", roundtripped.Acronym);
        Assert.Equal("Roundtrip Conference", roundtripped.Name);
        Assert.Equal(EntityState.Detached, db.Entry(roundtripped).State);

        // Act - invalidate against populated cache after successful save of a corresponding tracked entity
        var extra = Conference.Create("RT2", "Second", "desc", DateTime.UtcNow.AddYears(1));
        repo.Add(extra);
        await uow.SaveChangesAsync();

        // Assert - populated cache was invalidated using the consistent namespaced key
        Assert.Null(await cache.GetAsync<List<EfConferenceRepository.ConferenceCacheDto>>(cacheKey));
    }

    [Fact]
    public async Task PaperReport_CacheKey_IncludesMinCompletedReviews_AndInvalidationBumpsGeneration()
    {
        // Arrange
        if (!LiveTestsEnabled) return;

        await using var cache = new RedisCacheService(RedisConnection);
        Assert.True(cache.IsEnabled());

        using var db = NewInMemoryDb(nameof(PaperReport_CacheKey_IncludesMinCompletedReviews_AndInvalidationBumpsGeneration));
        db.Conferences.Add(Conference.Create("REP", "Report Conference", "desc", DateTime.UtcNow.AddYears(1)));
        await db.SaveChangesAsync();

        var query = new DapperPaperReportQuery(db, cache);
        var versionBefore = await cache.GetPaperReportVersionAsync();

        var keyMin0 = cache.BuildPaperReportCacheKey(versionBefore, 0);
        var keyMin2 = cache.BuildPaperReportCacheKey(versionBefore, 2);
        Assert.NotEqual(keyMin0, keyMin2);

        // Act - populate BOTH variants
        await query.GetPaperReviewSummaryAsync(0);
        await query.GetPaperReviewSummaryAsync(2);

        // Assert - both variant keys populated independently (minCompletedReviews in key)
        Assert.NotNull(await cache.GetAsync<List<PaperReportRow>>(keyMin0));
        Assert.NotNull(await cache.GetAsync<List<PaperReportRow>>(keyMin2));

        // Act - invalidate ALL variants after successful data save using generation/version key (no scan)
        await cache.InvalidatePaperReportsAsync();

        // Assert - generation advanced; active keys move to a new namespace so old variants are not read
        var versionAfter = await cache.GetPaperReportVersionAsync();
        Assert.Equal(versionBefore + 1, versionAfter);
        Assert.NotEqual(keyMin0, cache.BuildPaperReportCacheKey(versionAfter, 0));
        Assert.NotEqual(keyMin2, cache.BuildPaperReportCacheKey(versionAfter, 2));
    }

    [Fact]
    public async Task RedisCacheService_OwnsAndDisposesMultiplexer()
    {
        // Arrange
        if (!LiveTestsEnabled) return;

        var service = new RedisCacheService(RedisConnection);
        Assert.True(service.IsEnabled());
        await service.SetAsync("confhub:test:dispose", new List<string> { "x" });

        // Act
        await service.DisposeAsync();

        // Assert - disposed service rejects further use
        await Assert.ThrowsAsync<ObjectDisposedException>(() => service.GetAsync<string>("confhub:test:dispose"));
    }
}
