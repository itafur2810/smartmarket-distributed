namespace Inventory.Api.Features.Inventory.Common;

public sealed record ReservationRequest(
    Guid OrderId,
    Guid ProductId
);