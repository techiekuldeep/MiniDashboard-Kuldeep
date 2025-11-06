using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiniDashboard.Application.DTOs;
using MiniDashboard.App.ViewModels;

namespace MiniDashboard.App.Services
{
    public class ItemApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly LocalItemCache _cache;
        private const string ApiBaseUrl = "api/Items";

        public bool LastCallUsedCache { get; private set; }

        public ItemApiClient(HttpClient httpClient, LocalItemCache cache)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        // --- IApiClient (DTO signatures) ---

        public async Task<IReadOnlyList<ItemDto>> GetItemsAsync()
        {
            LastCallUsedCache = false;
            try
            {
                var dtos = await _httpClient.GetFromJsonAsync<List<ItemDto>>(ApiBaseUrl).ConfigureAwait(false)
                           ?? new List<ItemDto>();

                var vms = dtos.Select(FromDto).ToList();
                _ = _cache.SaveAsync(vms); // fire-and-forget best-effort

                return dtos;
            }
            catch (HttpRequestException)
            {
                var cached = await _cache.LoadAsync().ConfigureAwait(false);
                if (cached != null)
                {
                    LastCallUsedCache = true;
                    return cached.Select(ToDto).ToList();
                }
                throw;
            }
        }

        public async Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query)
        {
            LastCallUsedCache = false;
            try
            {
                var url = $"{ApiBaseUrl}/search?query={Uri.EscapeDataString(query ?? string.Empty)}";
                var dtos = await _httpClient.GetFromJsonAsync<List<ItemDto>>(url).ConfigureAwait(false)
                           ?? new List<ItemDto>();
                return dtos;
            }
            catch (HttpRequestException)
            {
                var cached = await _cache.LoadAsync().ConfigureAwait(false);
                if (cached != null)
                {
                    LastCallUsedCache = true;
                    var lower = (query ?? string.Empty).ToLowerInvariant();
                    return cached
                        .Where(i =>
                            (GetStringProp(i, "Title") ?? string.Empty).ToLowerInvariant().Contains(lower)
                            || (GetStringProp(i, "Description") ?? string.Empty).ToLowerInvariant().Contains(lower))
                        .Select(ToDto)
                        .ToList();
                }
                throw;
            }
        }

        public async Task<ItemDto> AddItemAsync(ItemDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiBaseUrl, dto).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var created = await response.Content.ReadFromJsonAsync<ItemDto>().ConfigureAwait(false);

                _ = RefreshCacheAsync();
                return created!;
            }
            catch (HttpRequestException)
            {
                throw;
            }
        }

        public async Task<ItemDto> UpdateItemAsync(ItemDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{dto.Id}", dto).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                var updated = await response.Content.ReadFromJsonAsync<ItemDto>().ConfigureAwait(false);

                _ = RefreshCacheAsync();
                return updated!;
            }
            catch (HttpRequestException)
            {
                throw;
            }
        }

        public async Task DeleteItemAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiBaseUrl}/{id}").ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                _ = RefreshCacheAsync();
            }
            catch (HttpRequestException)
            {
                throw;
            }
        }

        public async Task<ItemDto?> GetItemByIdAsync(int id)
        {
            LastCallUsedCache = false;
            try
            {
                var dto = await _httpClient.GetFromJsonAsync<ItemDto>($"{ApiBaseUrl}/{id}").ConfigureAwait(false);
                return dto;
            }
            catch (HttpRequestException)
            {
                var cached = await _cache.LoadAsync().ConfigureAwait(false);
                if (cached != null)
                {
                    LastCallUsedCache = true;
                    var vm = cached.FirstOrDefault(i => GetIntProp(i, "Id") == id);
                    return vm == null ? null : ToDto(vm);
                }
                throw;
            }
        }

        // --- Convenience ViewModel-based API for UI code ---

        public async Task<IReadOnlyList<ItemViewModel>> GetItemsViewModelsAsync()
        {
            try
            {
                var dtos = await GetItemsAsync().ConfigureAwait(false);
                return dtos.Select(FromDto).ToList();
            }
            catch
            {
                var cached = await _cache.LoadAsync().ConfigureAwait(false);
                if (cached != null) return cached;
                throw;
            }
        }

        public async Task<IReadOnlyList<ItemViewModel>> SearchItemsViewModelsAsync(string query)
        {
            try
            {
                var dtos = await SearchItemsAsync(query).ConfigureAwait(false);
                return dtos.Select(FromDto).ToList();
            }
            catch
            {
                var cached = await _cache.LoadAsync().ConfigureAwait(false);
                if (cached != null)
                {
                    var lower = (query ?? string.Empty).ToLowerInvariant();
                    return cached.Where(i =>
                        (GetStringProp(i, "Title") ?? string.Empty).ToLowerInvariant().Contains(lower) ||
                        (GetStringProp(i, "Description") ?? string.Empty).ToLowerInvariant().Contains(lower)
                    ).ToList();
                }
                throw;
            }
        }

        public async Task<ItemViewModel?> GetItemViewModelByIdAsync(int id)
        {
            var dto = await GetItemByIdAsync(id).ConfigureAwait(false);
            return dto == null ? null : FromDto(dto);
        }

        public async Task<ItemViewModel> AddItemViewModelAsync(ItemViewModel vm)
        {
            var dto = ToDto(vm);
            var created = await AddItemAsync(dto).ConfigureAwait(false);
            return FromDto(created);
        }

        public async Task<ItemViewModel> UpdateItemViewModelAsync(ItemViewModel vm)
        {
            var dto = ToDto(vm);
            var updated = await UpdateItemAsync(dto).ConfigureAwait(false);
            return FromDto(updated);
        }

        // --- Helpers ---

        private static ItemViewModel FromDto(ItemDto dto)
        {
            return new ItemViewModel(dto);
        }

        private static ItemDto ToDto(ItemViewModel vm)
        {
            if (vm == null) throw new ArgumentNullException(nameof(vm));

            // Create DTO instance without compile-time references to Title/Description
            ItemDto dto;
            try
            {
                dto = Activator.CreateInstance<ItemDto>();
            }
            catch
            {
                // If there is no public parameterless ctor, try non-generic approach
                dto = (ItemDto)Activator.CreateInstance(typeof(ItemDto), nonPublic: true)!;
            }

            // Map Id if present on both VM and DTO
            var id = GetIntProp(vm, "Id");
            var idProp = dto.GetType().GetProperty("Id");
            if (idProp != null)
            {
                try
                {
                    idProp.SetValue(dto, id);
                }
                catch
                {
                    // ignore failures (init-only or incompatible)
                }
            }

            // Map Title if DTO has it
            var title = GetStringProp(vm, "Title");
            var titleProp = dto.GetType().GetProperty("Title");
            if (titleProp != null && title != null)
            {
                try
                {
                    titleProp.SetValue(dto, title);
                }
                catch
                {
                    // ignore failures
                }
            }

            // Map Description if DTO has it
            var desc = GetStringProp(vm, "Description");
            var descProp = dto.GetType().GetProperty("Description");
            if (descProp != null && desc != null)
            {
                try
                {
                    descProp.SetValue(dto, desc);
                }
                catch
                {
                    // ignore failures
                }
            }

            return dto;
        }

        private static string? GetStringProp(object obj, string propName)
        {
            var p = obj.GetType().GetProperty(propName);
            if (p == null) return null;
            var val = p.GetValue(obj);
            return val?.ToString();
        }

        private static int GetIntProp(object obj, string propName)
        {
            var p = obj.GetType().GetProperty(propName);
            if (p == null) return -1;
            var val = p.GetValue(obj);
            if (val == null) return -1;

            try
            {
                return Convert.ToInt32(val);
            }
            catch
            {
                return -1;
            }
        }

        private async Task RefreshCacheAsync()
        {
            try
            {
                var dtos = await _httpClient.GetFromJsonAsync<List<ItemDto>>(ApiBaseUrl).ConfigureAwait(false);
                if (dtos != null)
                {
                    var vms = dtos.Select(FromDto).ToList();
                    await _cache.SaveAsync(vms).ConfigureAwait(false);
                }
            }
            catch
            {
                // best-effort: swallow errors
            }
        }
    }
}
