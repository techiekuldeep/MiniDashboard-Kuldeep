using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniDashboard.Domain.Entities;
using MiniDashboard.Domain.Interfaces;
using MiniDashboard.Infrastructure.Persistence;

namespace MiniDashboard.Infrastructure.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly ItemDbContext _context;
        private readonly ILogger<ItemRepository> _logger;

        // Inject the DbContext and ILogger<T>
        public ItemRepository(ItemDbContext context, ILogger<ItemRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Item> AddAsync(Item item)
        {
            _logger.LogInformation("Adding new item {Name}", item.Name);
            await _context.Items.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task DeleteAsync(Item item)
        {
            _logger.LogWarning("Deleting item with ID {Id}", item.Id);
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Item>> GetAllAsync()
        {
            return await _context.Items.AsNoTracking().ToListAsync();
        }

        public async Task<Item?> GetByIdAsync(int id)
        {
            return await _context.Items.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task UpdateAsync(Item item)
        {
            _logger.LogInformation("Updating item with ID {Id}", item.Id);
            // EF Core tracks the entity if retrieved, so simply calling SaveChanges is enough
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Item>> SearchAsync(string query)
        {
            // Simple case-insensitive search on Name or Description
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAllAsync();
            }

            var normalizedQuery = query.ToLower();

            return await _context.Items
                .AsNoTracking()
                .Where(i => i.Name.ToLower().Contains(normalizedQuery) ||
                            i.Description.ToLower().Contains(normalizedQuery))
                .ToListAsync();
        }
    }
}
