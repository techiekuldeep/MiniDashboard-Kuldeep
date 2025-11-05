using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MiniDashboard.Application.Features.Items.Commands;
using MiniDashboard.Domain.Interfaces;
using MiniDashboard.Infrastructure.Persistence;
using MiniDashboard.Infrastructure.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog early so startup problems are logged to console
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();

// SQL Server and DbContext (Infrastructure Layer)
builder.Services.AddDbContext<ItemDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Implementation
builder.Services.AddScoped<IItemRepository, ItemRepository>();

// CQRS with MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AddItemCommand).Assembly));

// Local caching
builder.Services.AddMemoryCache();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MiniDashboard API", Version = "v1" });
});

var app = builder.Build();

try
{
    Log.Information("Starting web host");

    // Only enable Swagger UI in Development (change during debugging if needed)
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "MiniDashboard API v1"));
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    // Make sure startup exceptions are visible
    Log.Fatal(ex, "Host terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
