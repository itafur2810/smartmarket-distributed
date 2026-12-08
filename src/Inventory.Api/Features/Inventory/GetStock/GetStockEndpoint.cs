using Inventory.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Features.Inventory.GetStock;

public static class GetStockEndpoint
{
    public static void MapGetStock(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/inventory/{productId:guid}",
            async (
                Guid productId,
                InventoryDbContext context,
                CancellationToken cancellationToken) =>
        {
            var stock = await context.Stocks
                .AsNoTracking()
                .Where(x => x.ProductId == productId)
                .Select(x => new
                {
                    x.ProductId,
                    x.AvailableQuantity,
                    x.ReservedQuantity,
                    x.Version
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (stock is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(stock);
        });
    }
}