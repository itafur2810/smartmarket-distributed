using Inventory.Api.Infrastructure.Persistence;
using SmartMarket.Contracts;

namespace Inventory.Api.Features.Inventory.Common;

public sealed class InventoryFinalizer(
    IServiceScopeFactory scopes)
{
    public async Task Handle(
        FinalizeInventory e, CancellationToken ct)
    {
        if (e.Version != 1)
            throw new InvalidOperationException("Version");

        using var scope = scopes.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<InventoryDbContext>();

        var service = scope.ServiceProvider
            .GetRequiredService<InventoryService>();

        await Reliability.Once(db, e.EventId, async () =>
        {
            var result = e.Approved
                ? await service.ConfirmAsync(e.CorrelationId, e.ProductId, ct)
                : await service.ReleaseAsync(e.CorrelationId, e.ProductId, ct);

            if (result.Code != InventoryResultCode.Success)
                throw new InvalidOperationException(result.Message);

            var next = new InventoryFinalized(
                Guid.NewGuid(),
                e.CorrelationId,
                DateTimeOffset.UtcNow,
                1,
                e.Approved);

            Reliability.Enqueue(
                db,
                next.EventId,
                "inventory.finalized",
                next);

        }, ct);
    }
}
