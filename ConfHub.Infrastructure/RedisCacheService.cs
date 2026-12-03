using System.Text.Json;
using StackExchange.Redis;

namespace ConfHub.Infrastructure;

/// <summary>
/// Redis cache-aside service with TTL and explicit invalidation.
/// Connects lazily and degrades to a cache miss when Redis is unavailable,
/// so the API starts and serves data from the database without a live cache.
/// </summary>
public class RedisCacheService : IDisposable, IAsyncDisposable
{
    /// <summary>Root namespace for all ConfHub cache keys.</summary>
    public const string KeyPrefix = "confhub";

    /// <summary>Namespaced key for the full conference list cache.</summary>
    public const string ConferenceAllKey = KeyPrefix + ":conferences:all";

    /// <summary>Namespaced key prefix for paper report summary cache variants.</summary>
    public const string PaperReportSummaryKeyPrefix = KeyPrefix + ":reports:papers:summary";

    /// <summary>Namespaced key holding the paper report cache generation/version number.</summary>
    public const string PaperReportVersionKey = KeyPrefix + ":reports:papers:version";

    /// <summary>Default cache-aside TTL.</summary>
    public static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly string? _connectionString;
    private readonly bool _enabled;
    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private IConnectionMultiplexer? _multiplexer;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of <see cref="RedisCacheService"/>.
    /// A null/whitespace connection string explicitly disables caching without any connection attempt.
    /// A configured but unreachable Redis only produces cache misses; it never fails startup or a database read.
    /// </summary>
    public RedisCacheService(string? connectionString)
    {
        _connectionString = string.IsNullOrWhiteSpace(connectionString) ? null : connectionString.Trim();
        _enabled = _connectionString is not null;
    }

    /// <summary>Returns true when a Redis connection string is configured.</summary>
    public bool IsEnabled() => _enabled;

    /// <summary>Builds the namespaced, versioned cache key for a paper report variant including <paramref name="minCompletedReviews"/>.</summary>
    public string BuildPaperReportCacheKey(long version, int minCompletedReviews) =>
        $"{PaperReportSummaryKeyPrefix}:v{version}:min{minCompletedReviews}";

    /// <summary>Returns the current paper report cache generation/version (0 when missing, disabled or unavailable).</summary>
    public virtual async Task<long> GetPaperReportVersionAsync(CancellationToken ct = default)
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return 0;

        try
        {
            var value = await db.StringGetAsync(PaperReportVersionKey, CommandFlags.None).ConfigureAwait(false);
            return value.HasValue && long.TryParse(value.ToString(), out var version) ? version : 0;
        }
        catch (RedisException)
        {
            return 0;
        }
    }

    /// <summary>Computes the active namespaced cache key for a paper report variant including <paramref name="minCompletedReviews"/>.</summary>
    public virtual async Task<string> GetPaperReportCacheKeyAsync(int minCompletedReviews, CancellationToken ct = default)
    {
        var version = await GetPaperReportVersionAsync(ct).ConfigureAwait(false);
        return BuildPaperReportCacheKey(version, minCompletedReviews);
    }

    /// <summary>Gets data from cache. Returns null on a miss, disabled cache, or unavailable Redis.</summary>
    public virtual async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return null;

        try
        {
            var value = await db.StringGetAsync(key, CommandFlags.None).ConfigureAwait(false);
            return value.HasValue ? JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions) : null;
        }
        catch (RedisException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Sets data in cache with TTL. Unavailable Redis is a no-op.</summary>
    public virtual async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default) where T : class
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return;

        try
        {
            var json = JsonSerializer.Serialize(value, JsonOptions);
            await db.StringSetAsync(key, json, ttl ?? DefaultTtl, When.Always, CommandFlags.None).ConfigureAwait(false);
        }
        catch (RedisException)
        {
        }
    }

    /// <summary>Returns the remaining TTL of a key, or null when missing, disabled or unavailable.</summary>
    public virtual async Task<TimeSpan?> GetTimeToLiveAsync(string key, CancellationToken ct = default)
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return null;

        try
        {
            return await db.KeyTimeToLiveAsync(key, CommandFlags.None).ConfigureAwait(false);
        }
        catch (RedisException)
        {
            return null;
        }
    }

    /// <summary>Removes data from cache (invalidation). Unavailable Redis is a no-op.</summary>
    public virtual async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return;

        try
        {
            await db.KeyDeleteAsync(key, CommandFlags.None).ConfigureAwait(false);
        }
        catch (RedisException)
        {
        }
    }

    /// <summary>Invalidates the conference cache using its consistent namespaced key.</summary>
    public virtual async Task InvalidateConferencesAsync(CancellationToken ct = default)
    {
        await RemoveAsync(ConferenceAllKey, ct).ConfigureAwait(false);
    }

    /// <summary>Invalidates ALL paper report cache variants by advancing the Redis generation/version key (no key scanning).</summary>
    public virtual async Task InvalidatePaperReportsAsync(CancellationToken ct = default)
    {
        var db = await TryGetDatabaseAsync(ct).ConfigureAwait(false);
        if (db is null) return;

        try
        {
            await db.StringIncrementAsync(PaperReportVersionKey, 1, CommandFlags.None).ConfigureAwait(false);
        }
        catch (RedisException)
        {
        }
    }

    /// <summary>Synchronous convenience wrapper for <see cref="GetAsync{T}"/>.</summary>
    public T? Get<T>(string key) where T : class => GetAsync<T>(key).GetAwaiter().GetResult();

    /// <summary>Synchronous convenience wrapper for <see cref="SetAsync{T}"/>.</summary>
    public void Set<T>(string key, T value, TimeSpan? ttl = null) where T : class =>
        SetAsync(key, value, ttl).GetAwaiter().GetResult();

    /// <summary>Synchronous convenience wrapper for <see cref="RemoveAsync"/>.</summary>
    public void Remove(string key) => RemoveAsync(key).GetAwaiter().GetResult();

    /// <summary>Synchronous convenience wrapper for <see cref="InvalidateConferencesAsync"/>.</summary>
    public void InvalidateConferences() => InvalidateConferencesAsync().GetAwaiter().GetResult();

    /// <summary>Synchronous convenience wrapper for <see cref="InvalidatePaperReportsAsync"/>.</summary>
    public void InvalidatePaperReports() => InvalidatePaperReportsAsync().GetAwaiter().GetResult();

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _multiplexer?.Dispose();
        _connectLock.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        if (_multiplexer is IAsyncDisposable asyncDisposable)
        {
            await asyncDisposable.DisposeAsync().ConfigureAwait(false);
        }
        else
        {
            _multiplexer?.Dispose();
        }
        _connectLock.Dispose();
        GC.SuppressFinalize(this);
    }

    private async Task<IDatabase?> TryGetDatabaseAsync(CancellationToken ct)
    {
        ThrowIfDisposed();
        if (!_enabled || _connectionString is null) return null;
        ct.ThrowIfCancellationRequested();

        if (_multiplexer is { IsConnected: true })
            return _multiplexer.GetDatabase();

        await _connectLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_multiplexer is { IsConnected: true })
                return _multiplexer.GetDatabase();

            if (_multiplexer is not null)
                return null;

            var options = ConfigurationOptions.Parse(_connectionString);
            options.AbortOnConnectFail = false;
            options.ConnectTimeout = 2000;
            options.ConnectRetry = 0;
            options.SyncTimeout = 2000;

            try
            {
                _multiplexer = await ConnectionMultiplexer.ConnectAsync(options).ConfigureAwait(false);
                return _multiplexer.IsConnected ? _multiplexer.GetDatabase() : null;
            }
            catch (Exception ex) when (ex is RedisException or ArgumentException or TimeoutException)
            {
                return null;
            }
        }
        finally
        {
            _connectLock.Release();
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
