using MiniDashboard.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDashboard.App.Services
{
    public interface IApiClient
    {
        // CRUD operations matching the required API endpoints
        Task<IReadOnlyList<ItemDto>> GetItemsAsync();
        Task<IReadOnlyList<ItemDto>> SearchItemsAsync(string query);
        Task<ItemDto?> GetItemByIdAsync(int id);
        Task<ItemDto> AddItemAsync(ItemDto item);
        Task<ItemDto> UpdateItemAsync(ItemDto item);
        Task DeleteItemAsync(int id);
    }
}
