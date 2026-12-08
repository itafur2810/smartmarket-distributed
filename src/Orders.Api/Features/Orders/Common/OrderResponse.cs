using Orders.Api.Domain.Enums;

namespace Orders.Api.Features.Orders.Common;

public sealed record OrderResponse(
    Guid Id,
    string CustomerId,
    decimal Total,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    long Version,
    IReadOnlyList<OrderItemResponse> Items
);

public sealed record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);