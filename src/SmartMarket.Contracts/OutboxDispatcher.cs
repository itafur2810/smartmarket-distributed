using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;
using System.Reflection.Metadata;

namespace SmartMarket.Contracts;

public sealed class OutboxDispatcher<TDb>(
    RabbitTransport rabbit,
    IServiceScopeFactory scopes,
    ILogger<OutboxDispatcher<TDb>> logger): BackgroundService where TDb : DbContext
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<TDb>();

                var rows = await db.Set<OutboxMessage>()
                    .Where(x => x.SentAt == null)
                    .OrderBy(x => x.CreatedAt)
                    .ThenBy(x => x.Id)
                    .Take(20)
                    .ToListAsync(ct);

                foreach (var row in rows)
                {
                    await rabbit.PublishRaw(
                        row.Key, row.Body, ct);

                    row.SentAt = DateTimeOffset.UtcNow;

                    await db.SaveChangesAsync(ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox pending");

                await Task.Delay(
                    TimeSpan.FromSeconds(5), ct);
            }
        }
    }
}
