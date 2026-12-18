using Microsoft.EntityFrameworkCore;
using SmartMarket.Contracts;
using System.Reflection.Metadata;
using Wolverine;

namespace Payment.Worker;

public sealed class PaymentConsumer(
    RabbitTransport rabbit,
    IServiceScopeFactory scopes,
    ILogger<PaymentConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await rabbit.Consume<InventoryReserved>(
                    "payment.reserved", Handle, ct);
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

    private async Task Handle(InventoryReserved e, CancellationToken ct)
    {
        if (e.Version != 1)
            throw new InvalidDataException("Version");

        using var scope = scopes.CreateScope();

        var bus = scope.ServiceProvider
            .GetRequiredService<IMessageBus>();

        var db = scope.ServiceProvider
            .GetRequiredService<PaymentsDbContext>();

        await Reliability.Once(db, e.EventId, async () =>
        {
            if (await db.Set<PaymentRecord>()
                .AnyAsync(x => x.Id == e.CorrelationId, ct))
                return;

            var result = await bus.
                InvokeAsync<PaymentDecided>(e, ct);

            db.Add(new PaymentRecord
            {
                Id = e.CorrelationId,
                Approved = result.Approved,
                Total = result.Total
            });

            Reliability.Enqueue(
                db,
                result.EventId,
                result.Approved
                    ? "payment.approved"
                    : "payment.rejected",
                result);
        }, ct);

    }
}
