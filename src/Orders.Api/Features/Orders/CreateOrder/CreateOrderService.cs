using Orders.Api.Domain.Entities;
using Orders.Api.Domain.Enums;
using Orders.Api.Features.Orders.Common;
using Orders.Api.Infrastructure.Persistence;
using SmartMarket.Contracts;

namespace Orders.Api.Features.Orders.CreateOrder;

public sealed class CreateOrderService
{
    private readonly OrdersDbContext _context;

    public CreateOrderService(
        OrdersDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponse> ExecuteAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var orderId = Guid.NewGuid();

        var order = new Order
        {
            Id = orderId,
            CustomerId = request.CustomerId.Trim(),
            Status = OrderStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now,
            Version = 0
        };

        foreach (var item in request.Items)
        {
            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                ProductId = item.ProductId,
                ProductName = item.ProductName.Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        order.Total = order.Items.Sum(
            x => x.Quantity * x.UnitPrice);

        _context.Orders.Add(order);

        var singleItem = order.Items.Single();

        var e = new OrderCreated(
            Guid.NewGuid(),
            order.Id,
            DateTimeOffset.UtcNow,
            1,
            singleItem.ProductId,
            singleItem.Quantity,
            order.Total);

        Reliability.Enqueue(
            _context,
            e.EventId,
            "order.created",
            e);

        await _context.SaveChangesAsync(
            cancellationToken);

        return order.ToResponse();
    }
}