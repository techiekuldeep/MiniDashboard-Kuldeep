using Microsoft.Extensions.Caching.Memory;
using MiniDashboard.Application.DTOs;

namespace MiniDashboard.App.Services
{
    public class MemoryCacheService : ICachingService
    {
        private readonly IMemoryCache _cache;
        private static readonly MemoryCacheEntryOptions DefaultOptions = new MemoryCacheEntryOptions
        {
            // Cache items expire after 5 minutes of inactivity
            SlidingExpiration = TimeSpan.FromMinutes(5),
            // Absolute expiration after 30 minutes, regardless of activity
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };

        public MemoryCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<IReadOnlyList<ItemDto>?> GetItemsAsync(string cacheKey)
        {
            _cache.TryGetValue(cacheKey, out IReadOnlyList<ItemDto>? items);
            return Task.FromResult(items);
        }

        public Task SetItemsAsync(string cacheKey, IReadOnlyList<ItemDto> items)
        {
            _cache.Set(cacheKey, items, DefaultOptions);
            return Task.CompletedTask;
        }

        public void Remove(string cacheKey)
        {
            _cache.Remove(cacheKey);
        }
    }
}
