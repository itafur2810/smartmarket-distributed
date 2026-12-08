namespace Inventory.Api.Features.Inventory.Common;

public static class InventoryHttpResult
{
    public static IResult From(
        InventoryOperationResult result)
    {
        return result.Code switch
        {
            InventoryResultCode.Success =>
                Results.Ok(result),

            InventoryResultCode.InvalidRequest =>
                Results.BadRequest(result),

            InventoryResultCode.NotFound =>
                Results.NotFound(result),

            InventoryResultCode.InsufficientStock =>
                Results.Conflict(result),

            InventoryResultCode.InvalidState =>
                Results.Conflict(result),

            InventoryResultCode.ConcurrencyConflict =>
                Results.Conflict(result),

            InventoryResultCode.ReservationConflict =>
                Results.Conflict(result),

            _ => Results.StatusCode(500)
        };
    }
}