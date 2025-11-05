using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDashboard.Infrastructure.Persistence;

namespace MiniDashboard.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<MiniDashboard.Api.Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove any existing registrations related to the app's DbContext/providers
                var descriptorsToRemove = services
                    .Where(d => d.ServiceType != null && (
                        d.ServiceType == typeof(ItemDbContext) ||
                        d.ServiceType == typeof(DbContextOptions<ItemDbContext>) ||
                        (d.ServiceType.IsGenericType && (
                            d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>) ||
                            d.ServiceType.GetGenericTypeDefinition() == typeof(Microsoft.EntityFrameworkCore.IDbContextFactory<>)
                        )) ||
                        (d.ServiceType.FullName != null && (
                            d.ServiceType.FullName.Contains("DbContext") ||
                            d.ServiceType.FullName.Contains("DbContextOptions") ||
                            d.ServiceType.FullName.Contains("IDbContextFactory")
                        ))
                    ))
                    .ToList();

                foreach (var descriptor in descriptorsToRemove)
                {
                    services.Remove(descriptor);
                }

                // Register the in-memory provider for testing (do NOT call UseInternalServiceProvider)
                services.AddDbContext<ItemDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });

                // Register a hosted service that will seed the DB using the app's real service provider on startup
                services.AddHostedService<TestDbSeederHostedService>();
            });
        }
    }
}
