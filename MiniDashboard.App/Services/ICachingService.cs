using MiniDashboard.Application.DTOs;

namespace MiniDashboard.App.Services
{
    public interface ICachingService
    {
        // CRUD operations tailored for caching DTOs
        Task<IReadOnlyList<ItemDto>?> GetItemsAsync(string cacheKey);
        Task SetItemsAsync(string cacheKey, IReadOnlyList<ItemDto> items);
        void Remove(string cacheKey);
    }
}
