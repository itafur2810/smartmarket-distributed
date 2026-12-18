using Microsoft.EntityFrameworkCore;
using Payment.Worker;
using SmartMarket.Contracts;
using Wolverine;

var builder = Host.CreateApplicationBuilder(args);

// RabbitMQ transport
builder.Services.AddSingleton(new RabbitTransport(
    Environment.GetEnvironmentVariable("SMARTMARKET_AMQP")
    ?? throw new InvalidOperationException(
        "Missing SMARTMARKET_AMQP")));

// Wolverine configuration
builder.UseWolverine(opts => 
    opts.Discovery.IncludeAssembly(
        typeof(PaymentHandler).Assembly));

// Background consumer
builder.Services.AddHostedService<PaymentConsumer>();

builder.Services.AddDbContext<PaymentsDbContext>(o =>
    o.UseNpgsql(
        builder.Configuration.GetConnectionString("Payments")
        ?? throw new InvalidOperationException(
            "Missing Payments")));

builder.Services.AddHostedService<OutboxDispatcher<PaymentsDbContext>>();

await builder.Build().RunAsync();
