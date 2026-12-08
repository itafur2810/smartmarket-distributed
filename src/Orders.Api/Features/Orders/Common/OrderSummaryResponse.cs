using Orders.Api.Domain.Enums;

namespace Orders.Api.Features.Orders.Common;

public sealed record OrderSummaryResponse(
    Guid Id,
    string CustomerId,
    decimal Total,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    int ItemCount
);