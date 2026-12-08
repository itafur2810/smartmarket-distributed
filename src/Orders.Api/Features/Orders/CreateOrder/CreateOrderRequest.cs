namespace Orders.Api.Features.Orders.CreateOrder;

public sealed record CreateOrderRequest(
    string CustomerId,
    List<CreateOrderItemRequest> Items
);

public sealed record CreateOrderItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);