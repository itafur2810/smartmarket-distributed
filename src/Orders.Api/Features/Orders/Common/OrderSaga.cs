using Microsoft.EntityFrameworkCore;
using Orders.Api.Domain.Enums;
using Orders.Api.Infrastructure.Persistence;
using SmartMarket.Contracts;

namespace Orders.Api.Features.Orders.Common;

public sealed class OrderSaga(IServiceScopeFactory scopes)
{
    public Task Rejected(
        InventoryRejected e, CancellationToken ct)
        => Apply(e.EventId, e.CorrelationId, e.Version, (db, o) =>
        {
            if (o.Status == OrderStatus.Rejected)
                return;

            if (o.Status != OrderStatus.Pending)
                throw new InvalidOperationException();

            o.Status = OrderStatus.Rejected;
        }, ct);

    public Task Paid(
        PaymentDecided e, CancellationToken ct)
        => Apply(e.EventId, e.CorrelationId, e.Version, (db, o) =>
        {
            var target = e.Approved
                ? OrderStatus.PaymentApproved
                : OrderStatus.Compensating;

            if (o.Status == target
                || (e.Approved && o.Status == OrderStatus.Completed)
                || (e.Approved && o.Status == OrderStatus.Rejected))
                return;

            o.Status = target;

            var next = new FinalizeInventory(
                Guid.NewGuid(),
                o.Id,
                DateTimeOffset.UtcNow,
                1,
                o.Items.Single().ProductId,
                e.Approved);

            Reliability.Enqueue(
                db, next.EventId, "inventory.finalize", next);
        }, ct);

    public Task Finalized(
        InventoryFinalized e, CancellationToken ct)
        => Apply(e.EventId, e.CorrelationId, e.Version, (db, o) =>
        {
            var target = e.Approved
                ? OrderStatus.Completed
                : OrderStatus.Rejected;

            if (o.Status == target)
                return;

            var expected = e.Approved
                ? OrderStatus.PaymentApproved
                : OrderStatus.Compensating;

            if (o.Status != expected)
                throw new InvalidOperationException("Order status");

            o.Status = target;
        }, ct);

    private async Task Apply(
        Guid id,
        Guid orderId,
        int version,
        Action<OrdersDbContext, Domain.Entities.Order> change,
        CancellationToken ct)
    {
        if (version != 1)
            throw new InvalidDataException("Version");

        using var scope = scopes.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<OrdersDbContext>();

        await Reliability.Once(db, id, async () =>
        {
            var o = await db.Orders
                .Include(x => x.Items)
                .SingleAsync(x => x.Id == orderId, ct);

            var oldStatus = o.Status;

            change(db, o);

            if (oldStatus != o.Status)
            {
                o.Version++;
                o.UpdatedAt = DateTimeOffset.UtcNow;
            }
        }, ct);
    }
}
