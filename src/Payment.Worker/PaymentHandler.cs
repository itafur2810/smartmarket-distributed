using SmartMarket.Contracts;

namespace Payment.Worker;

public static class PaymentHandler
{
    public static PaymentDecided Handle(InventoryReserved e) => new(
        Guid.NewGuid(),
        e.CorrelationId,
        DateTimeOffset.UtcNow,
        1,
        e.Total <= 500000,
        e.Total);
}
