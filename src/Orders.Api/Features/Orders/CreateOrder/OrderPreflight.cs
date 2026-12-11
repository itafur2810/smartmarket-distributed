using Orders.Api.Infrastructure.Clientes;
using SmartMarket.Contracts.Inventory;

namespace Orders.Api.Features.Orders.CreateOrder;

public sealed class OrderPreflight(
    CatalogClient catalog,
    InventoryRpc.InventoryRpcClient inventory)
{
    public async Task<CreateOrderRequest?> PrepareAsync(
        CreateOrderRequest request,
        CancellationToken ct)
    {
        var items = new List<CreateOrderItemRequest>();

        foreach (var item in request.Items)
        {
            // REST: consultar información oficial del producto
            var product = await catalog.GetAsync(item.ProductId, ct);

            if (product is null)
                return null;

            // gRPC: verificar disponibilidad de inventario
            var stock = await inventory.CheckStockAsync(
                new CheckStockRequest
                {
                    ProductId = item.ProductId.ToString(),
                    Quantity = item.Quantity
                },
                deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: ct);

            if (!stock.Found || !stock.Available)
                return null;

            items.Add(item with
            {
                ProductName = product.Name,
                UnitPrice = product.Price
            });
        }

        return request with
        {
            Items = items
        };
    }
}
