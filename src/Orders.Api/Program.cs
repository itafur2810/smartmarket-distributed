using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Features.Orders.CreateOrder;
using Orders.Api.Features.Orders.GetOrder;
using Orders.Api.Features.Orders.GetOrders;
using Orders.Api.Infrastructure.HealthChecks;
using Orders.Api.Infrastructure.Persistence;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Database
var connectionString =
    builder.Configuration.GetConnectionString("OrdersDb")
    ?? throw new InvalidOperationException(
        "Connection string 'OrdersDb' was not found.");

builder.Services.AddDbContext<OrdersDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Application services
builder.Services.AddScoped<CreateOrderService>();

// JSON configuration
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "orders_database",
        tags: ["ready"],
        timeout: TimeSpan.FromSeconds(5));

var app = builder.Build();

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
    Service = "Orders.Api",
    Version = "1.0.0",
    Status = "Running"
});

// Orders endpoints
app.MapCreateOrder();

app.MapGetOrder();

app.MapGetOrders();

app.Run();