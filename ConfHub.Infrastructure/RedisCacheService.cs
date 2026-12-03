using System.Text.Json;
using StackExchange.Redis;

namespace ConfHub.Infrastructure;

/// <summary>
/// Redis cache-aside service with TTL and explicit invalidation.
/// Uses consistent namespaced keys, owns and disposes its own multiplexer,
/// exposes async APIs, never swallows connection failures,
/// and explicitly disables caching when configuration is missing.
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

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IConnectionMultiplexer? _multiplexer;
    private readonly IDatabase? _db;
    private readonly bool _enabled;
    private readonly TimeSpan _defaultTtl = TimeSpan.FromMinutes(30);
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of <see cref="RedisCacheService"/>.
    /// </summary>
    /// <param name="connectionString">Redis connection string (e.g. localhost:6379). Null/whitespace explicitly disables caching.</param>
    /// <exception cref="RedisConnectionException">Thrown when a configured connection cannot be established.</exception>
    public RedisCacheService(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            _enabled = false;
            _multiplexer = null;
            _db = null;
            return;
        }

        var options = ConfigurationOptions.Parse(connectionString);
        options.AbortOnConnectFail = true;

        _multiplexer = ConnectionMultiplexer.Connect(options);
        _db = _multiplexer.GetDatabase();
        _enabled = true;
    }

    /// <summary>Returns true if caching is enabled.</summary>
    public bool IsEnabled() => _enabled;

    /// <summary>Builds the namespaced, versioned cache key for a paper report variant including <paramref name="minCompletedReviews"/>.</summary>
    public string BuildPaperReportCacheKey(long version, int minCompletedReviews) =>
        $"{PaperReportSummaryKeyPrefix}:v{version}:min{minCompletedReviews}";

    /// <summary>Returns the current paper report cache generation/version (0 when missing or disabled).</summary>
    public async Task<long> GetPaperReportVersionAsync(CancellationToken ct = default)
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return 0;
        ct.ThrowIfCancellationRequested();
        var value = await _db.StringGetAsync(PaperReportVersionKey, CommandFlags.None).ConfigureAwait(false);
        return value.HasValue && long.TryParse(value.ToString(), out var version) ? version : 0;
    }

    /// <summary>Computes the active namespaced cache key for a paper report variant including <paramref name="minCompletedReviews"/>.</summary>
    public async Task<string> GetPaperReportCacheKeyAsync(int minCompletedReviews, CancellationToken ct = default)
    {
        var version = await GetPaperReportVersionAsync(ct).ConfigureAwait(false);
        return BuildPaperReportCacheKey(version, minCompletedReviews);
    }

    /// <summary>Gets data from cache. Returns null if key not found or caching disabled. Connection failures are not swallowed.</summary>
    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return null;
        ct.ThrowIfCancellationRequested();
        var value = await _db.StringGetAsync(key, CommandFlags.None).ConfigureAwait(false);
        if (!value.HasValue) return null;
        return JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions);
    }

    /// <summary>Sets data in cache with TTL.</summary>
    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default) where T : class
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return;
        ct.ThrowIfCancellationRequested();
        var json = JsonSerializer.Serialize(value, JsonOptions);
        await _db.StringSetAsync(key, json, ttl ?? _defaultTtl, When.Always, CommandFlags.None).ConfigureAwait(false);
    }

    /// <summary>Removes data from cache (invalidation).</summary>
    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return;
        ct.ThrowIfCancellationRequested();
        await _db.KeyDeleteAsync(key, CommandFlags.None).ConfigureAwait(false);
    }

    /// <summary>Invalidates the conference cache using its consistent namespaced key.</summary>
    public virtual async Task InvalidateConferencesAsync(CancellationToken ct = default)
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return;
        ct.ThrowIfCancellationRequested();
        await _db.KeyDeleteAsync(ConferenceAllKey, CommandFlags.None).ConfigureAwait(false);
    }

    /// <summary>Invalidates ALL paper report cache variants by advancing the Redis generation/version key (no key scanning).</summary>
    public virtual async Task InvalidatePaperReportsAsync(CancellationToken ct = default)
    {
        ThrowIfDisposed();
        if (!_enabled || _db is null) return;
        ct.ThrowIfCancellationRequested();
        await _db.StringIncrementAsync(PaperReportVersionKey, 1, CommandFlags.None).ConfigureAwait(false);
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
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
