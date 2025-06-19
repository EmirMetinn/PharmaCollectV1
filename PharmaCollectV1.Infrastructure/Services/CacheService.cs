using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace PharmaCollectV1.Infrastructure.Services
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key) where T : class;
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class;
        Task RemoveAsync(string key);
        Task RemoveByPatternAsync(string pattern);
        Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> getItem, TimeSpan? expiration = null) where T : class;
    }

    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<MemoryCacheService> _logger;
        private readonly HashSet<string> _cacheKeys;
        private readonly object _lock = new object();

        public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
            _cacheKeys = new HashSet<string>();
        }

        public Task<T?> GetAsync<T>(string key) where T : class
        {
            try
            {
                if (_memoryCache.TryGetValue(key, out var value))
                {
                    _logger.LogDebug("Cache hit for key: {Key}", key);
                    return Task.FromResult(value as T);
                }

                _logger.LogDebug("Cache miss for key: {Key}", key);
                return Task.FromResult<T?>(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache value for key: {Key}", key);
                return Task.FromResult<T?>(null);
            }
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
        {
            try
            {
                var options = new MemoryCacheEntryOptions();
                
                if (expiration.HasValue)
                {
                    options.AbsoluteExpirationRelativeToNow = expiration.Value;
                }
                else
                {
                    options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30); // Default 30 dakika
                }

                options.Priority = CacheItemPriority.Normal;
                options.RegisterPostEvictionCallback((k, v, reason, state) =>
                {
                    lock (_lock)
                    {
                        _cacheKeys.Remove(k.ToString() ?? string.Empty);
                    }
                    _logger.LogDebug("Cache evicted for key: {Key}, Reason: {Reason}", k, reason);
                });

                _memoryCache.Set(key, value, options);
                
                lock (_lock)
                {
                    _cacheKeys.Add(key);
                }

                _logger.LogDebug("Cache set for key: {Key}, Expiration: {Expiration}", key, expiration);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache value for key: {Key}", key);
                return Task.CompletedTask;
            }
        }

        public Task RemoveAsync(string key)
        {
            try
            {
                _memoryCache.Remove(key);
                
                lock (_lock)
                {
                    _cacheKeys.Remove(key);
                }

                _logger.LogDebug("Cache removed for key: {Key}", key);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache value for key: {Key}", key);
                return Task.CompletedTask;
            }
        }

        public Task RemoveByPatternAsync(string pattern)
        {
            try
            {
                List<string> keysToRemove;
                
                lock (_lock)
                {
                    keysToRemove = _cacheKeys.Where(k => k.Contains(pattern)).ToList();
                }

                foreach (var key in keysToRemove)
                {
                    _memoryCache.Remove(key);
                    lock (_lock)
                    {
                        _cacheKeys.Remove(key);
                    }
                }

                _logger.LogDebug("Cache removed by pattern: {Pattern}, Keys removed: {Count}", pattern, keysToRemove.Count);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache values by pattern: {Pattern}", pattern);
                return Task.CompletedTask;
            }
        }

        public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> getItem, TimeSpan? expiration = null) where T : class
        {
            var cachedValue = await GetAsync<T>(key);
            if (cachedValue != null)
            {
                return cachedValue;
            }

            var item = await getItem();
            if (item != null)
            {
                await SetAsync(key, item, expiration);
            }

            return item;
        }
    }

    // Cache key constants
    public static class CacheKeys
    {
        public const string ECZANE_LIST = "eczane_list";
        public const string ECZANE_BY_ID = "eczane_by_id_{0}";
        public const string IHALE_LIST = "ihale_list";
        public const string IHALE_BY_ID = "ihale_by_id_{0}";
        public const string URUN_LIST = "urun_list";
        public const string KATEGORI_LIST = "kategori_list";
        public const string MARKA_LIST = "marka_list";
        public const string ILCE_LIST = "ilce_list";
        public const string SATIS_ILAN_BY_ECZANE = "satis_ilan_by_eczane_{0}";
        public const string TESLIMAT_BY_ECZANE = "teslimat_by_eczane_{0}";
        
        public static string GetEczaneKey(int id) => string.Format(ECZANE_BY_ID, id);
        public static string GetIhaleKey(int id) => string.Format(IHALE_BY_ID, id);
        public static string GetSatisIlanByEczaneKey(int eczaneId) => string.Format(SATIS_ILAN_BY_ECZANE, eczaneId);
        public static string GetTeslimatByEczaneKey(int eczaneId) => string.Format(TESLIMAT_BY_ECZANE, eczaneId);
    }
} 