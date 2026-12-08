using Inventory.Api.Features.Inventory.Common;

namespace Inventory.Api.Features.Inventory.ReleaseStock;

public static class ReleaseStockEndpoint
{
    public static void MapReleaseStock(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/inventory/release", async (
            ReservationRequest request,
            InventoryService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ReleaseAsync(
                request.OrderId,
                request.ProductId,
                cancellationToken);

            return InventoryHttpResult.From(result);
        });
    }
}