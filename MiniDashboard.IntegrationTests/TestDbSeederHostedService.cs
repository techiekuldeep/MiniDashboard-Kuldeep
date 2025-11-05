using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MiniDashboard.Domain.Entities;
using MiniDashboard.Infrastructure.Persistence;

namespace MiniDashboard.IntegrationTests
{
    public class TestDbSeederHostedService : IHostedService
    {
        private readonly IServiceProvider _provider;
        private readonly ILogger<TestDbSeederHostedService> _logger;

        public TestDbSeederHostedService(IServiceProvider provider, ILogger<TestDbSeederHostedService> logger)
        {
            _provider = provider;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ItemDbContext>();

                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                db.Items.Add(new Item("Seed Item 1", "Initial item for testing GET.", 10.00m));
                db.Items.Add(new Item("Seed Item 2", "Another item to verify list count.", 20.00m));
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred seeding the database. Error: {Message}", ex.Message);
            }

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}