namespace HailouAICore.Services.Services.Interfaces
{
    public interface IRedisService
    {
        Task<string?> GetValueAsync(string key);
        Task SetValueAsync(string key, string value, TimeSpan? expiry = null);
        Task<bool> DeleteKeyAsync(string key);
        Task<bool> UpdateValueAsync(string key, string newValue, TimeSpan? expiry = null);
        Task<bool> KeyExistsAsync(string key);
        Task<bool> KeyHasValueAsync(string key);
        Task<TimeSpan?> GetKeyTtlAsync(string key);
    }
}
