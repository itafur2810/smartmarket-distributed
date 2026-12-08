using Orders.Api.Domain.Entities;

namespace Orders.Api.Features.Orders.Common;

public static class OrderMapper
{
    public static OrderResponse ToResponse(
        this Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CustomerId,
            order.Total,
            order.Status,
            order.CreatedAt,
            order.UpdatedAt,
            order.Version,
            order.Items
                .OrderBy(x => x.ProductName)
                .Select(x => new OrderItemResponse(
                    x.Id,
                    x.ProductId,
                    x.ProductName,
                    x.Quantity,
                    x.UnitPrice,
                    x.Quantity * x.UnitPrice
                ))
                .ToList()
        );
    }
}