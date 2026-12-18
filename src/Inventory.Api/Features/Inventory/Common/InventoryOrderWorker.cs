using Inventory.Api.Infrastructure.Persistence;
using SmartMarket.Contracts;

namespace Inventory.Api.Features.Inventory.Common;

public class InventoryOrderWorker(
    RabbitTransport rabbit,
    IServiceScopeFactory scopes,
    ILogger<InventoryOrderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while(!ct.IsCancellationRequested)
        {
            try
            {
                await rabbit.Consume<OrderCreated>(
                    "inventory.orders", Handle, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Broker unavailable");

                await Task.Delay(
                    TimeSpan.FromSeconds(5), ct);
            }
        }
    }

    private async Task Handle(OrderCreated e, CancellationToken ct)
    {
        if (e.Version != 1)
            throw new InvalidDataException("Version");

        using var scope = scopes.CreateScope();

        var service = scope.ServiceProvider
            .GetRequiredService<InventoryService>();

        var db = scope.ServiceProvider
            .GetRequiredService<InventoryDbContext>();

        await Reliability.Once(db, e.EventId, async () =>
        {
            var result = await service.ReserveAsync(
                e.CorrelationId,
                e.ProductId,
                e.Quantity,
                ct);

            if (result.Code == InventoryResultCode.Success)
            {
                var next = new InventoryReserved(
                    Guid.NewGuid(),
                    e.CorrelationId,
                    DateTimeOffset.UtcNow,
                    1,
                    e.ProductId,
                    e.Quantity,
                    e.Total);

                Reliability.Enqueue(
                    db, next.EventId, "inventory.reserved", next);
            }
            else if (result.Code is InventoryResultCode.InsufficientStock
                or InventoryResultCode.NotFound)
            {
                var next = new InventoryRejected(
                    Guid.NewGuid(),
                    e.CorrelationId,
                    DateTimeOffset.UtcNow,
                    1,
                    result.Message);

                Reliability.Enqueue(
                    db, next.EventId, "inventory.rejected", next);
            }
            else
            {
                throw new InvalidOperationException(
                    result.Message);
            }

        }, ct);

    }
}
