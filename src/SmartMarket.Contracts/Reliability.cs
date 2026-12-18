using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace SmartMarket.Contracts;

public sealed class OutboxMessage
{
    public Guid Id { get; set; }
    public string Key { get; set; }
    public string Body { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
}

public sealed class InboxMessage
{
    public Guid Id { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
}

public static class Reliability
{
    public static void Configure(ModelBuilder b)
    {
        b.Entity<OutboxMessage>()
            .ToTable("outbox_messages");

        b.Entity<OutboxMessage>()
            .HasIndex(x => x.SentAt);

        b.Entity<InboxMessage>()
            .ToTable("inbox_messages");
    }

    public static void Enqueue<T>(
        DbContext db, Guid id, string key, T message)
    {
        db.Add(new OutboxMessage
        {
            Id = id,
            Key = key,
            Body = JsonSerializer.Serialize(message),
            CreatedAt = DateTimeOffset.UtcNow
        });
    }

    public static async Task Once(
        DbContext db, Guid id,
        Func<Task> action, CancellationToken ct)
    {
        await using var tx =
            await db.Database.BeginTransactionAsync(ct);

        if (await db.Set<InboxMessage>()
            .AnyAsync(x => x.Id == id, ct))
            return;

        db.Add(new InboxMessage
        {
            Id = id,
            ReceivedAt = DateTimeOffset.UtcNow
        });

        await action();

        await db.SaveChangesAsync(ct);

        await tx.CommitAsync(ct);
    }
}
