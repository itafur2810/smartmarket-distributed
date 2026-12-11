using Grpc.Core;
using Inventory.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SmartMarket.Contracts.Inventory;

namespace Inventory.Api.Features.Inventory.GrpcServices;

public sealed class InventoryGrpcService(InventoryDbContext db): InventoryRpc.InventoryRpcBase
{
    public override async Task<CheckStockReply> CheckStock(
        CheckStockRequest request,
        ServerCallContext context)
    {
        if (!Guid.TryParse(request.ProductId, out var id)
            || id == Guid.Empty
            || request.Quantity <= 0)
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Invalid product or quantity"));
        }

        var stock = await db.Stocks
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.ProductId == id,
                context.CancellationToken);

        return new CheckStockReply
        {
            Found = stock is not null,
            Available = stock is not null
                && stock.AvailableQuantity >= request.Quantity,
            AvailableQuantity = stock?.AvailableQuantity ?? 0
        };
    }
}
