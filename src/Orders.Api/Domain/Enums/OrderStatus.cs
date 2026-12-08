namespace Orders.Api.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,
    InventoryReserved = 2,
    PaymentPending = 3,
    PaymentApproved = 4,
    Completed = 5,
    Compensating = 6,
    Rejected = 7
}