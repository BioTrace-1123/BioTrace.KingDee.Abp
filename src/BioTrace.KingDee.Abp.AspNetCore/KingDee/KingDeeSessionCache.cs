using Microsoft.Extensions.Caching.Memory;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace BioTrace.KingDee.Abp.KingDee;

public class KingDeeSessionCache : IKingDeeSessionCache, ISingletonDependency
{
    private const string TokenCacheKeyPrefix = "KingDee_TOKEN_";
    private readonly IMemoryCache _memoryCache;
    private readonly IClock _clock;

    public KingDeeSessionCache(IMemoryCache memoryCache, IClock clock)
    {
        _memoryCache = memoryCache;
        _clock = clock;
    }

    public Task<KingDeeToken?> GetTokenAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("缓存键不能为空", nameof(key));
        }

        var cacheKey = GetCacheKey(key);
        if (!_memoryCache.TryGetValue(cacheKey, out KingDeeToken? token) || token == null)
        {
            return Task.FromResult<KingDeeToken?>(null);
        }

        if (token.IsExpired(_clock))
        {
            _memoryCache.Remove(cacheKey);
            return Task.FromResult<KingDeeToken?>(null);
        }

        return Task.FromResult<KingDeeToken?>(token);
    }

    public Task SetSessionAsync(string key, KingDeeToken token, TimeSpan slidingExpiration, TimeSpan absoluteExpiration)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("缓存键不能为空", nameof(key));
        }

        ArgumentNullException.ThrowIfNull(token);

        var cacheOptions = new MemoryCacheEntryOptions
        {
            SlidingExpiration = slidingExpiration,
            AbsoluteExpirationRelativeToNow = absoluteExpiration
        };

        _memoryCache.Set(GetCacheKey(key), token, cacheOptions);
        return Task.CompletedTask;
    }

    public Task RemoveTokenAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("缓存键不能为空", nameof(key));
        }

        _memoryCache.Remove(GetCacheKey(key));
        return Task.CompletedTask;
    }

    private static string GetCacheKey(string key) => $"{TokenCacheKeyPrefix}{key}";
}
