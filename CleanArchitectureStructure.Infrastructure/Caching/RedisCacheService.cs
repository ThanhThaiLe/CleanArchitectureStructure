using CleanArchitectureStructure.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace CleanArchitectureStructure.Infrastructure.Caching
{
    // ============================================
    // Infrastructure/Caching/RedisCacheService.cs
    // ============================================
    public class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
        {
            _redis = redis;
            _logger = logger;
        }

        public async Task<T> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync(key);
                return value.IsNullOrEmpty ? default : JsonSerializer.Deserialize<T>(value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache get error: {Key}", key);
                return default;
            }
        }
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var db = _redis.GetDatabase();
                var serialized = JsonSerializer.Serialize(value);

                // FIX: Use 'expiry:' named argument
                await db.StringSetAsync(key, serialized, expiry: (Expiration)expiration);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache set error: {Key}", key);
            }
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache remove error: {Key}", key);
            }
        }

        public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            try
            {
                var endpoints = _redis.GetEndPoints();
                var server = _redis.GetServer(endpoints.First());
                var db = _redis.GetDatabase();
                var keys = server.Keys(pattern: $"{prefix}*").ToArray();
                if (keys.Any()) await db.KeyDeleteAsync(keys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache remove by prefix error: {Prefix}", prefix);
            }
        }
    }

}
