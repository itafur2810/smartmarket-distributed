namespace Inventory.Api.Features.Inventory.ReserveStock;

public sealed record ReserveStockRequest(
    Guid OrderId,
    Guid ProductId,
    int Quantity
);