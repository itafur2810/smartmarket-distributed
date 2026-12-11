using Inventory.Api.Features.Inventory.Common;
using Inventory.Api.Features.Inventory.ConfirmStock;
using Inventory.Api.Features.Inventory.GetStock;
using Inventory.Api.Features.Inventory.ReleaseStock;
using Inventory.Api.Features.Inventory.ReserveStock;
using Inventory.Api.Infrastructure.HealthChecks;
using Inventory.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Inventory.Api.Features.Inventory.GrpcServices;

var builder = WebApplication.CreateBuilder(args);

// Database
var connectionString =
    builder.Configuration.GetConnectionString("InventoryDb")
    ?? throw new InvalidOperationException(
        "Connection string 'InventoryDb' was not found.");

builder.Services.AddDbContext<InventoryDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Business services
builder.Services.AddScoped<InventoryService>();

// JSON configuration
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "inventory_database",
        tags: ["ready"],
        timeout: TimeSpan.FromSeconds(5));

// Kestrel configuration
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5003, o =>
        o.Protocols = HttpProtocols.Http1);

    options.ListenLocalhost(5004, o =>
        o.Protocols = HttpProtocols.Http2);
});

// gRPC services
builder.Services.AddGrpc();

var app = builder.Build();

// Development seed data
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<InventoryDbContext>();

    await InventoryDbSeeder.SeedAsync(context);
}

// Health endpoints
app.MapHealthChecks("/health");

app.MapHealthChecks(
    "/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    });

app.MapHealthChecks(
    "/health/ready",
    new HealthCheckOptions
    {
        Predicate = check =>
            check.Tags.Contains("ready")
    });

// Service information
app.MapGet("/", () => new
{
    Service = "Inventory.Api",
    Version = "1.0.0",
    Status = "Running"
});

// Inventory endpoints
app.MapGetStock();

app.MapReserveStock();

app.MapReleaseStock();

app.MapConfirmStock();

// gRPC endpoints
app.MapGrpcService<InventoryGrpcService>();

app.Run();