using Inventory.Api.Features.Inventory.Common;

namespace Inventory.Api.Features.Inventory.ReserveStock;

public static class ReserveStockEndpoint
{
    public static void MapReserveStock(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/inventory/reserve", async (
            ReserveStockRequest request,
            InventoryService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ReserveAsync(
                request.OrderId,
                request.ProductId,
                request.Quantity,
                cancellationToken);

            return InventoryHttpResult.From(result);
        });
    }
}