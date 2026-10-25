using System.Collections.Concurrent;
using System.Text.Json;
using StackExchange.Redis;

namespace HRManagement.API.Service
{
    public class RedisService : IRedisService
    {
        private readonly IConnectionMultiplexer? _multiplexer;
        private readonly IDatabase? _database;
        private static readonly ConcurrentDictionary<string, (string Json, DateTime? Expiry)> _memoryCache = new();

        public RedisService(IConnectionMultiplexer? redis = null)
        {
            try
            {
                _multiplexer = redis;
                if (redis != null && redis.IsConnected)
                {
                    _database = redis.GetDatabase();
                }
            }
            catch
            {
                _database = null;
            }
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan? expiry = null)
        {
            var json = JsonSerializer.Serialize(value);
            var expiryDate = expiry.HasValue ? DateTime.UtcNow.Add(expiry.Value) : (DateTime?)null;

            // Always update in-memory cache as reliable fallback
            _memoryCache[key] = (json, expiryDate);

            // If Redis connection is active, also save in Redis
            if (_multiplexer != null && _multiplexer.IsConnected)
            {
                try
                {
                    var db = _database ?? _multiplexer.GetDatabase();
                    await db.StringSetAsync(
                        key,
                        json,
                        expiry.HasValue
                            ? new Expiration(expiry.Value)
                            : Expiration.Default);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RedisService] Redis SetAsync failed, using in-memory cache: {ex.Message}");
                }
            }
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            // 1. If Redis is connected, try reading from Redis first
            if (_multiplexer != null && _multiplexer.IsConnected)
            {
                try
                {
                    var db = _database ?? _multiplexer.GetDatabase();
                    var value = await db.StringGetAsync(key);

                    if (!value.IsNullOrEmpty)
                    {
                        return JsonSerializer.Deserialize<T>(value!);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RedisService] Redis GetAsync failed, using in-memory cache: {ex.Message}");
                }
            }

            // 2. Check in-memory fallback
            if (_memoryCache.TryGetValue(key, out var cached))
            {
                if (cached.Expiry.HasValue && cached.Expiry.Value < DateTime.UtcNow)
                {
                    _memoryCache.TryRemove(key, out _);
                    return default;
                }

                return JsonSerializer.Deserialize<T>(cached.Json);
            }

            return default;
        }

        public async Task RemoveAsync(string key)
        {
            _memoryCache.TryRemove(key, out _);

            if (_multiplexer != null && _multiplexer.IsConnected)
            {
                try
                {
                    var db = _database ?? _multiplexer.GetDatabase();
                    await db.KeyDeleteAsync(key);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RedisService] Redis KeyDeleteAsync failed: {ex.Message}");
                }
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            if (_multiplexer != null && _multiplexer.IsConnected)
            {
                try
                {
                    var db = _database ?? _multiplexer.GetDatabase();
                    if (await db.KeyExistsAsync(key))
                    {
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RedisService] Redis KeyExistsAsync failed: {ex.Message}");
                }
            }

            if (_memoryCache.TryGetValue(key, out var cached))
            {
                if (cached.Expiry.HasValue && cached.Expiry.Value < DateTime.UtcNow)
                {
                    _memoryCache.TryRemove(key, out _);
                    return false;
                }
                return true;
            }

            return false;
        }
    }
}