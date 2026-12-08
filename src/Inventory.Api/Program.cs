var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGet("/", () => new
{
    Service = "Inventory.Api",
    Version = "1.0.0",
    Status = "Running"
});

app.Run();