using Inventory.Api.Features.Inventory.Common;

namespace Inventory.Api.Features.Inventory.ConfirmStock;

public static class ConfirmStockEndpoint
{
    public static void MapConfirmStock(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/inventory/confirm", async (
            ReservationRequest request,
            InventoryService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ConfirmAsync(
                request.OrderId,
                request.ProductId,
                cancellationToken);

            return InventoryHttpResult.From(result);
        });
    }
}