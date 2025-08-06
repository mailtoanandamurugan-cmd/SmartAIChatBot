using Microsoft.Extensions.Caching.Memory;
using SmartAIChatBot.Interfaces;

namespace SmartAIChatBot.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            _cache.TryGetValue(key, out T value);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration)
        {
            _cache.Set(key, value, absoluteExpiration);
            return Task.CompletedTask;
        }
    }
}
