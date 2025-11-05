using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using MiniDashboard.App.ViewModels;
using MiniDashboard.App.Services;
using System;
using WinApp = System.Windows;

namespace MiniDashboard.App
{
    
    public partial class App : WinApp.Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(services);
                })
                .Build();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // --- 1. Infrastructure Services ---

            // Register IMemoryCache for the caching service
            services.AddMemoryCache();

            // Register Caching Service
            services.AddSingleton<ICachingService, MemoryCacheService>();

            // Register HttpClient configuration
            services.AddHttpClient<IApiClient, ItemApiClient>(client =>
            {
                // Set the base address to your running API (use the HTTPS URL from MiniDashboard.Api's launchSettings.json)
                // IMPORTANT: Update this URL to match your API's running address (e.g., https://localhost:7187)
                client.BaseAddress = new Uri("https://localhost:7187/");
                // --- FIX: Set a short timeout for responsive error handling/caching fallback ---
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            // --- 2. ViewModels and Views ---

            // Register ViewModels as Transient or Singleton
            services.AddSingleton<MainViewModel>();

            // Register the main window
            services.AddSingleton<MainWindow>(s => new MainWindow()
            {
                // Set the DataContext to the resolved MainViewModel
                DataContext = s.GetRequiredService<MainViewModel>()
            });
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            // Load initial data when the app starts
            var mainViewModel = _host.Services.GetRequiredService<MainViewModel>();
            await mainViewModel.LoadItemsAsync();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}
