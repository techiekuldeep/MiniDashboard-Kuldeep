using MiniDashboard.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDashboard.Domain.Interfaces
{
    // Repository contract for persistence operations
    public interface IItemRepository
    {
        // CRUD Operations
        Task<Item?> GetByIdAsync(int id);
        Task<IReadOnlyList<Item>> GetAllAsync();
        Task<Item> AddAsync(Item item);
        Task UpdateAsync(Item item);
        Task DeleteAsync(Item item);

        //Search Operation (defined by the requirement) 
        Task<IReadOnlyList<Item>> SearchAsync(string query);
    }
}
