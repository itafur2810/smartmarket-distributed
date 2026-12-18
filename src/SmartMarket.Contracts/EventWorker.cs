using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection.Metadata;

namespace SmartMarket.Contracts;

public sealed class EventWorker<T>(
    RabbitTransport rabbit,
    string queue,
    Func<T, CancellationToken, Task> handler,
    ILogger logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await rabbit.Consume<T>(queue, Retry, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Consumer disconnected: {Queue}", queue);

                await Task.Delay(
                    TimeSpan.FromSeconds(5), ct);
            }
        }
    }

    private async Task Retry(T e, CancellationToken ct)
    {
        for (int attemp = 1; ; attemp++)
        {
            try
            {
                await handler(e, ct);
                return;
            }
            catch (Exception ex)
                when (attemp < 3 && !ct.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Retry {Attempt}", attemp);

                await Task.Delay(attemp * 1000, ct);
            }
        }
    }
}
