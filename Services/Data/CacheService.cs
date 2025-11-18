using System.Collections.Concurrent;

namespace SmartEduApp.Services.Data;

/// <summary>
/// 缓存服务 - 提供内存缓存功能
/// </summary>
public class CacheService
{
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(30);
    private const int MaxCacheItems = 100;

    /// <summary>
    /// 获取缓存项
    /// </summary>
    public T? Get<T>(string key) where T : class
    {
        if (_cache.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _cache.TryRemove(key, out _);
                return null;
            }

            entry.LastAccessTime = DateTime.Now;
            return entry.Value as T;
        }

        return null;
    }

    /// <summary>
    /// 设置缓存项
    /// </summary>
    public void Set<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        // 如果缓存已满，清理过期项
        if (_cache.Count >= MaxCacheItems)
        {
            CleanExpiredItems();
        }

        // 如果仍然满了，移除最旧的项
        if (_cache.Count >= MaxCacheItems)
        {
            RemoveOldestItem();
        }

        var entry = new CacheEntry
        {
            Value = value,
            ExpirationTime = DateTime.Now.Add(expiration ?? _defaultExpiration),
            LastAccessTime = DateTime.Now
        };

        _cache[key] = entry;
    }

    /// <summary>
    /// 移除缓存项
    /// </summary>
    public void Remove(string key)
    {
        _cache.TryRemove(key, out _);
    }

    /// <summary>
    /// 获取缓存项（异步）
    /// </summary>
    public Task<T?> GetAsync<T>(string key) where T : class
    {
        return Task.FromResult(Get<T>(key));
    }

    /// <summary>
    /// 设置缓存项（异步）
    /// </summary>
    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        Set(key, value, expiration);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 移除缓存项（异步）
    /// </summary>
    public Task RemoveAsync(string key)
    {
        Remove(key);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 清空所有缓存
    /// </summary>
    public void Clear()
    {
        _cache.Clear();
    }

    /// <summary>
    /// 检查缓存项是否存在
    /// </summary>
    public bool Exists(string key)
    {
        if (_cache.TryGetValue(key, out var entry))
        {
            if (entry.IsExpired)
            {
                _cache.TryRemove(key, out _);
                return false;
            }
            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取或添加缓存项
    /// </summary>
    public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null) where T : class
    {
        var cached = Get<T>(key);
        if (cached != null)
        {
            return cached;
        }

        var value = await factory();
        if (value != null)
        {
            Set(key, value, expiration);
        }

        return value;
    }

    /// <summary>
    /// 清理过期项
    /// </summary>
    private void CleanExpiredItems()
    {
        var expiredKeys = _cache
            .Where(kvp => kvp.Value.IsExpired)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _cache.TryRemove(key, out _);
        }
    }

    /// <summary>
    /// 移除最旧的项
    /// </summary>
    private void RemoveOldestItem()
    {
        var oldestKey = _cache
            .OrderBy(kvp => kvp.Value.LastAccessTime)
            .Select(kvp => kvp.Key)
            .FirstOrDefault();

        if (oldestKey != null)
        {
            _cache.TryRemove(oldestKey, out _);
        }
    }

    /// <summary>
    /// 获取缓存统计信息
    /// </summary>
    public CacheStatistics GetStatistics()
    {
        return new CacheStatistics
        {
            TotalItems = _cache.Count,
            ExpiredItems = _cache.Count(kvp => kvp.Value.IsExpired)
        };
    }

    private class CacheEntry
    {
        public object Value { get; set; } = null!;
        public DateTime ExpirationTime { get; set; }
        public DateTime LastAccessTime { get; set; }

        public bool IsExpired => DateTime.Now > ExpirationTime;
    }
}

/// <summary>
/// 缓存统计信息
/// </summary>
public class CacheStatistics
{
    public int TotalItems { get; set; }
    public int ExpiredItems { get; set; }
}
