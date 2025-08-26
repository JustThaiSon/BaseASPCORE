using HailouAICore.Services.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace HailouAICore.Services.Services
{
    public class RedisService : IRedisService
    {
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase _db;

        public RedisService(IConfiguration configuration)
        {
            var redisHost = configuration["Redis:Host"];
            var redisPort = configuration["Redis:Port"];
            var redisPassword = configuration["Redis:Password"];

            var options = new ConfigurationOptions
            {
                EndPoints = { $"{redisHost}:{redisPort}" },
                Password = redisPassword,
                AbortOnConnectFail = false
            };

            _redis = ConnectionMultiplexer.Connect(options);
            _db = _redis.GetDatabase();
        }
        
        public async Task<string?> GetValueAsync(string key)
        {
            return await _db.StringGetAsync(key);
        }

        public async Task SetValueAsync(string key, string value, TimeSpan? expiry = null)
        {
            await _db.StringSetAsync(key, value, expiry);
        }
        public async Task<bool> DeleteKeyAsync(string key)
        {
            return await _db.KeyDeleteAsync(key);
        }
        public async Task<bool> UpdateValueAsync(string key, string newValue, TimeSpan? expiry = null)
        {
            if (await _db.KeyExistsAsync(key))
            {
                await _db.StringSetAsync(key, newValue, expiry);
                return true;
            }
            return false;
        }
        public async Task<bool> KeyExistsAsync(string key)
        {
            return await _db.KeyExistsAsync(key);
        }

        public async Task<bool> KeyHasValueAsync(string key)
        {
            if (!await _db.KeyExistsAsync(key))
            {
                return false;
            }

            string value = await _db.StringGetAsync(key);
            return !string.IsNullOrEmpty(value);
        }
        public async Task<TimeSpan?> GetKeyTtlAsync(string key)
        {
            if (!await _db.KeyExistsAsync(key))
            {
                return null;
            }

            return await _db.KeyTimeToLiveAsync(key);
        }

    }
}
