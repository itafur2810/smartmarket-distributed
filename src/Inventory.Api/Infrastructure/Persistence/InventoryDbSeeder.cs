using Inventory.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Infrastructure.Persistence;

public static class InventoryDbSeeder
{
    public static async Task SeedAsync(
        InventoryDbContext context,
        CancellationToken cancellationToken = default)
    {
        var stocks = new List<Stock>
        {
            CreateStock(
                "00000000-0000-0000-0000-000000000001",
                50),

            CreateStock(
                "00000000-0000-0000-0000-000000000002",
                80),

            CreateStock(
                "00000000-0000-0000-0000-000000000003",
                20),

            CreateStock(
                "00000000-0000-0000-0000-000000000004",
                35),

            CreateStock(
                "00000000-0000-0000-0000-000000000005",
                60)
        };

        var productIds = stocks
            .Select(x => x.ProductId)
            .ToList();

        var existingIds = await context.Stocks
            .Where(x => productIds.Contains(x.ProductId))
            .Select(x => x.ProductId)
            .ToListAsync(cancellationToken);

        var missingStocks = stocks
            .Where(x => !existingIds.Contains(x.ProductId))
            .ToList();

        if (missingStocks.Count == 0)
        {
            return;
        }

        context.Stocks.AddRange(missingStocks);

        await context.SaveChangesAsync(
            cancellationToken);
    }

    private static Stock CreateStock(
        string productId,
        int quantity)
    {
        return new Stock
        {
            Id = Guid.NewGuid(),
            ProductId = Guid.Parse(productId),
            AvailableQuantity = quantity,
            ReservedQuantity = 0,
            Version = 0
        };
    }
}