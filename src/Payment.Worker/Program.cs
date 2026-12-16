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

await builder.Build().RunAsync();
