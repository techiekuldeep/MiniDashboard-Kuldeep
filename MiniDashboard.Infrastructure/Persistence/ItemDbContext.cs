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
                // --- Seeding Data ---
                entity.HasData(
                    new { Id = 1, Name = "Laptop Dock", Description = "High-speed USB-C docking station.", Price = 149.99m },
                    new { Id = 2, Name = "Mechanical Keyboard", Description = "TKL keyboard with brown switches.", Price = 95.50m },
                    new { Id = 3, Name = "4K Monitor", Description = "27-inch 4K UHD display.", Price = 450.00m }
                );
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}