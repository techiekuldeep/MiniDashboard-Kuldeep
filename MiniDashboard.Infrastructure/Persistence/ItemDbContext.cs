using Microsoft.EntityFrameworkCore;
using MiniDashboard.Domain.Entities;

namespace MiniDashboard.Infrastructure.Persistence
{
    public class ItemDbContext : DbContext
    {
        // Constructor that accepts DbContextOptions (for DI and configuration)
        public ItemDbContext(DbContextOptions<ItemDbContext> options) : base(options)
        {
        }

        // DbSet for the Item Aggregate Root
        public DbSet<Item> Items { get; set; }

        // Optional: Fluent API configuration for the Item entity
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the Item entity mapping
            modelBuilder.Entity<Item>(entity =>
            {
                // Ensure Id is the Primary Key
                entity.HasKey(e => e.Id);

                // Configure properties
                entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}