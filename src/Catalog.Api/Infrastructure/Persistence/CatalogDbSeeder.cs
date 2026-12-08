using Catalog.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Infrastructure.Persistence;

public static class CatalogDbSeeder
{
    public static async Task SeedAsync(
        CatalogDbContext context,
        CancellationToken cancellationToken = default)
    {
        var products = new List<Product>
        {
            new()
            {
                Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000001"),
                Name = "Teclado mecánico",
                Description = "Teclado mecánico USB",
                Price = 150000m
            },
            new()
            {
                Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000002"),
                Name = "Mouse inalámbrico",
                Description = "Mouse inalámbrico ergonómico",
                Price = 85000m
            },
            new()
            {
                Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000003"),
                Name = "Monitor 24 pulgadas",
                Description = "Monitor Full HD",
                Price = 650000m
            },
            new()
            {
                Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000004"),
                Name = "Audífonos Bluetooth",
                Description = "Audífonos inalámbricos",
                Price = 120000m
            },
            new()
            {
                Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000005"),
                Name = "Hub USB-C",
                Description = "Adaptador multipuerto USB-C",
                Price = 95000m
            }
        };

        var productIds = products
            .Select(x => x.Id)
            .ToList();

        var existingIds = await context.Products
            .Where(x => productIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var missingProducts = products
            .Where(x => !existingIds.Contains(x.Id))
            .ToList();

        if (missingProducts.Count == 0)
        {
            return;
        }

        await context.Products.AddRangeAsync(
            missingProducts,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}