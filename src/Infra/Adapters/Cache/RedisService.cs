using System.Text.Json;
using Payment.Application.Shared.Interfaces;
using StackExchange.Redis;

namespace Payment.Infra.Adapters.Cache
{
    public class RedisCacheService(IConnectionMultiplexer connectionMultiplexer) : ICacheService
    {
        private readonly IDatabase _db = connectionMultiplexer.GetDatabase();

        public async Task<T?> GetAsync<T>(string key)
        {
            RedisValue value = await _db.StringGetAsync(key);
            return value.IsNullOrEmpty ? default : JsonSerializer.Deserialize<T>(value!);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            string? json = JsonSerializer.Serialize(value);
            await _db.StringSetAsync(key, json, expiry);
        }

        public async Task RemoveAsync(string key)
        {
            await _db.KeyDeleteAsync(key);
        }
    }
}