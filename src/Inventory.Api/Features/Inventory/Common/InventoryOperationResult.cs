namespace Inventory.Api.Features.Inventory.Common;

public enum InventoryResultCode
{
    Success,
    InvalidRequest,
    NotFound,
    InsufficientStock,
    InvalidState,
    ConcurrencyConflict,
    ReservationConflict
}

public sealed record InventoryOperationResult(
    InventoryResultCode Code,
    string Message,
    Guid? ReservationId = null,
    string? Status = null
);