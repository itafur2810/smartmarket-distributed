using Catalog.Api.Features.Products.CreateProduct;
using Catalog.Api.Features.Products.GetProductById;
using Catalog.Api.Features.Products.GetProducts;
using Catalog.Api.Infrastructure.HealthChecks;
using Catalog.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
var connectionString =
    builder.Configuration.GetConnectionString("CatalogDb")
    ?? throw new InvalidOperationException(
        "Connection string 'CatalogDb' was not found.");

builder.Services.AddDbContext<CatalogDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "catalog_database",
        tags: ["ready"],
        timeout: TimeSpan.FromSeconds(5));

var app = builder.Build();

// Development seed data
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<CatalogDbContext>();

    await CatalogDbSeeder.SeedAsync(context);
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
    Service = "Catalog.Api",
    Version = "1.0.0",
    Status = "Running"
});

// Product endpoints
app.MapGetProducts();

app.MapGetProductById();

app.MapCreateProduct();

app.Run();