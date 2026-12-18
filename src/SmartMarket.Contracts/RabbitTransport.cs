using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SmartMarket.Contracts;

public sealed class RabbitTransport(string uri)
{
    private const string Exchange = "smartmarket.events";
    private const string Dead = "smartmarket.dead";

    private ConnectionFactory Factory => new()
    {
        Uri = new Uri(uri)
    };

    private static async Task Topology(
        IChannel ch, CancellationToken ct)
    {
        await ch.ExchangeDeclareAsync(
            Exchange, "topic",
            durable: true,
            cancellationToken: ct);

        await ch.ExchangeDeclareAsync(
            Dead, "fanout",
            durable: true,
            cancellationToken: ct);

        await ch.QueueDeclareAsync(
            "smartmarket.failed", true, false, false,
            cancellationToken: ct);

        await ch.QueueBindAsync(
            "smartmarket.failed", Dead, "",
            cancellationToken: ct);

        foreach (var (queue, key) in new[]
        {
            ("inventory.orders", "order.created"),
            ("payment.reserved", "inventory.reserved"),
            ("audit.events", "#"),

            // Saga
            ("orders.rejected", "inventory.rejected"),
            ("orders.approved", "payment.approved"),
            ("orders.payment-rejected", "payment.rejected"),
            ("inventory.finalize", "inventory.finalize"),
            ("orders.finalized", "inventory.finalized")
        })
        {
            await ch.QueueDeclareAsync(
                queue, true, false, false,
                new Dictionary<string, object?>
                {
                    ["x-dead-letter-exchange"] = Dead
                },
                cancellationToken: ct);

            await ch.QueueBindAsync(
                queue, Exchange, key,
                cancellationToken: ct);
        }
    }

    public async Task Publish<T>(
        string key, T message, CancellationToken ct)
        => await PublishRaw(
            key,
            JsonSerializer.Serialize(message),
            ct);

    public async Task PublishRaw(
        string key, string body, CancellationToken ct)
    {
        await using var conn =
            await Factory.CreateConnectionAsync(ct);

        await using var ch =
            await conn.CreateChannelAsync(
                new CreateChannelOptions(true, true), ct);

        await Topology(ch, ct);

        var props = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await ch.BasicPublishAsync(
            Exchange,
            key,
            true,
            props,
            System.Text.Encoding.UTF8.GetBytes(body),
            ct);
    }

    public async Task Consume<T>(
        string queue,
        Func<T, CancellationToken, Task> handle,
        CancellationToken ct)
    {
        await using var conn =
            await Factory.CreateConnectionAsync(ct);

        await using var ch =
            await conn.CreateChannelAsync(
                cancellationToken: ct);

        await Topology(ch, ct);

        await ch.BasicQosAsync(0, 1, false, ct);

        var consumer = new AsyncEventingBasicConsumer(ch);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var message =
                    JsonSerializer.Deserialize<T>(ea.Body.Span)
                    ?? throw new InvalidDataException("Empty event");

                await handle(message, ct);

                await ch.BasicAckAsync(
                    ea.DeliveryTag, false, ct);
            }
            catch (OperationCanceledException)
                when (ct.IsCancellationRequested)
            {
                // Closing channel requeues unacked deliveries.
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);

                await ch.BasicNackAsync(
                    ea.DeliveryTag, false, false, ct);
            }
        };

        await ch.BasicConsumeAsync(
            queue, false, consumer,
            cancellationToken: ct);

        await Task.Delay(Timeout.Infinite, ct);
    }
}