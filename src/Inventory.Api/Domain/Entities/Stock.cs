namespace Inventory.Api.Domain.Entities;

public sealed class Stock
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public int AvailableQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public long Version { get; set; }
}