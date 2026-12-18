using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Features.Orders.CreateOrder;
using Orders.Api.Features.Orders.GetOrder;
using Orders.Api.Features.Orders.GetOrders;
using Orders.Api.Infrastructure.Clientes;
using Orders.Api.Infrastructure.HealthChecks;
using Orders.Api.Infrastructure.Persistence;
using System.Text.Json.Serialization;
using SmartMarket.Contracts.Inventory;
using SmartMarket.Contracts;
using Orders.Api.Features.Orders.Common;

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
builder.Services.AddScoped<OrderPreflight>();

// HTTP clients
builder.Services.AddHttpClient<CatalogClient>(http =>
{
    http.BaseAddress = new Uri(
        builder.Configuration["Services:Catalog"]
        ?? "http://locahost:5001");

    http.Timeout = TimeSpan.FromSeconds(5);
});

// gRPC clients
builder.Services.AddGrpcClient<InventoryRpc.InventoryRpcClient>(o =>
{
    o.Address = new Uri(
        builder.Configuration["Services:InventoryGrpc"]
        ?? "http://localhost:5004");
});

// JSON configuration
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

// Messaging AMQP
builder.Services.AddSingleton(new RabbitTransport(
    Environment.GetEnvironmentVariable("SMARTMARKET_AMQP")
    ?? throw new InvalidOperationException(
        "Missing SMARTMARKET_AMQP")));

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "orders_database",
        tags: ["ready"],
        timeout: TimeSpan.FromSeconds(5));

// Outbox Dispatcher
builder.Services.AddHostedService<OutboxDispatcher<OrdersDbContext>>();

// Order Saga
builder.Services.AddSingleton<OrderSaga>();

void Listen<T>(
    string queue,
    Func<OrderSaga, T, CancellationToken, Task> handle)
{
    builder.Services.AddSingleton<IHostedService>(sp =>
        new EventWorker<T>(
            sp.GetRequiredService<RabbitTransport>(),
            queue,
            (e, ct) => handle(
                sp.GetRequiredService<OrderSaga>(), e, ct),
            sp.GetRequiredService<ILogger<EventWorker<T>>>()));
}

Listen<InventoryRejected>(
    "orders.rejected", (s, e, ct) => s.Rejected(e, ct));

Listen<PaymentDecided>(
    "orders.approved", (s, e, ct) => s.Paid(e, ct));

Listen<PaymentDecided>(
    "orders.payment-rejected", (s, e, ct) => s.Paid(e, ct));

Listen<InventoryFinalized>(
    "orders.finalized", (s, e, ct) => s.Finalized(e, ct));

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
