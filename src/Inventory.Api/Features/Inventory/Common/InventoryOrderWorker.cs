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

        var result = await service.ReserveAsync(
            e.CorrelationId,
            e.ProductId,
            e.Quantity,
            ct);

        if (result.Code == InventoryResultCode.Success)
        {
            await rabbit.Publish(
                "inventory.reserved",
                new InventoryReserved(
                    Guid.NewGuid(),
                    e.CorrelationId,
                    DateTimeOffset.UtcNow,
                    1,
                    e.ProductId,
                    e.Quantity,
                    e.Total), 
                ct);
        } else if (result.Code is InventoryResultCode.InsufficientStock
            or InventoryResultCode.NotFound)
        {
            await rabbit.Publish(
                "inventory.rejected",
                new InventoryRejected(
                    Guid.NewGuid(),
                    e.CorrelationId,
                    DateTimeOffset.UtcNow,
                    1,
                    result.Message),
                ct);
        }
        else
        {
            throw new InvalidOperationException(
                result.Message);
        }

        logger.LogInformation(
            "Order {OrderId}: {Code}",
            e.CorrelationId,
            result.Code);
    }
}
