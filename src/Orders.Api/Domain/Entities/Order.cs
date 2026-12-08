using Orders.Api.Domain.Enums;

namespace Orders.Api.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; set; }

    public string CustomerId { get; set; }
        = string.Empty;

    public decimal Total { get; set; }

    public OrderStatus Status { get; set; }
        = OrderStatus.Pending;

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public long Version { get; set; }

    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();
}