using MiniDashboard.Application.DTOs;
using System.Net.Http;
using System.Net.Http.Json;

namespace MiniDashboard.App.Services
{
    public class ItemApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ICachingService _cacheService;
        private const string CacheKey = "AllItemsList";
        private const string ApiBaseUrl = "api/Items"; // Relative path

        public bool LastCallUsedCache { get; internal set; }

        public ItemApiClient(HttpClient httpClient, ICachingService cacheService)
        {
            _httpClient = httpClient;
            _cacheService = cacheService;
        }

        private async Task<T> ExecuteApiCallAsync<T>(Func<Task<T>> apiCall, string errorMessage, bool cacheBust = false)
        {
            try
            {
                if (cacheBust)
                {
                    _cacheService.Remove(CacheKey);
                }
                T result = await apiCall();
                // If successful, update the cache for the main list if T is a list
                if (result is IReadOnlyList<ItemDto> updatedList)
                {
                    await _cacheService.SetItemsAsync(CacheKey, updatedList);
                }
                return result;
            }
            catch (HttpRequestException ex)
            {
                // **Offline/Error Handling Logic:**
                // If a connection error occurs, try to retrieve cached data.
                if (typeof(T) == typeof(IReadOnlyList<ItemDto>))
                {
                    var cachedItems = await _cacheService.GetItemsAsync(CacheKey);
                    if (cachedItems != null)
                    {
                        // Return cached data for offline/error mode
                        return (T)cachedItems;
                    }
                }
                // Re-throw if no cached data available or operation is write-related
                throw new Exception(errorMessage, ex);
            }
        }

        public Task<IReadOnlyList<ItemDto>> GetItemsAsync() => ExecuteApiCallAsync(
            async () => await _httpClient.GetFromJsonAsync<IReadOnlyList<ItemDto>>(ApiBaseUrl) ?? new List<ItemDto>(),
            "Could not load items from the API. Check connection."
        );

        public Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query) => ExecuteApiCallAsync(
            async () => await _httpClient.GetFromJsonAsync<IReadOnlyList<ItemDto>>($"{ApiBaseUrl}/search?query={query}") ?? new List<ItemDto>(),
            "Could not search items. Check connection."
        );

        public Task<ItemDto?> GetItemByIdAsync(int id) => ExecuteApiCallAsync(
            async () => await _httpClient.GetFromJsonAsync<ItemDto>($"{ApiBaseUrl}/{id}"),
            "Could not retrieve item details. Check connection."
        );

        public Task<ItemDto> AddItemAsync(ItemDto item) => ExecuteApiCallAsync(
            async () => (await _httpClient.PostAsJsonAsync(ApiBaseUrl, item)).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<ItemDto>().Result!,
            "Could not add item.", true // Cache Bust on successful write
        );

        public Task<ItemDto> UpdateItemAsync(ItemDto item) => ExecuteApiCallAsync(
            async () => (await _httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{item.Id}", item)).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<ItemDto>().Result!,
            "Could not update item.", true // Cache Bust on successful write
        );

        public Task DeleteItemAsync(int id) => ExecuteApiCallAsync(
            async () => (await _httpClient.DeleteAsync($"{ApiBaseUrl}/{id}")).EnsureSuccessStatusCode().IsSuccessStatusCode,
            "Could not delete item.", true // Cache Bust on successful write
        );
    }
}
