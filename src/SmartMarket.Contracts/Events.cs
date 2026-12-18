namespace SmartMarket.Contracts;

public sealed record OrderCreated(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    Guid ProductId,
    int Quantity,
    decimal Total);

public sealed record InventoryReserved(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    Guid ProductId,
    int Quantity,
    decimal Total);

public sealed record InventoryRejected(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    string Reason);

public sealed record PaymentDecided(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    bool Approved,
    decimal Total);

public sealed record FinalizeInventory(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    Guid ProductId,
    bool Approved);

public sealed record InventoryFinalized(
    Guid EventId,
    Guid CorrelationId,
    DateTimeOffset OcurrentAt,
    int Version,
    bool Approved);