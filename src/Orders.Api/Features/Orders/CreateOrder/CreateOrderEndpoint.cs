namespace Orders.Api.Features.Orders.CreateOrder;

public static class CreateOrderEndpoint
{
    public static void MapCreateOrder(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders", async (
            CreateOrderRequest request,
            CreateOrderService service,
            OrderPreflight preflight,
            CancellationToken cancellationToken) =>
        {
            var errors =
                CreateOrderValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            if (request.Items.Count != 1)
            {
                return Results.BadRequest(new
                {
                    message = "One item in this lab"
                });
            }

            CreateOrderRequest? prepared;

            try
            {
                prepared = await preflight.PrepareAsync(request, cancellationToken);
            }
            catch (HttpRequestException)
            {
                return Results.StatusCode(503);
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                return Results.StatusCode(503);
            }

            if (prepared is null)
            {
                return Results.Conflict(new
                {
                    message = "Product unavailable"
                });
            }

            errors =
                CreateOrderValidator.Validate(prepared);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            // Persist order
            var order = await service.ExecuteAsync(prepared, cancellationToken);

            return Results.Created(
                $"/api/orders/{order.Id}",
                order);
        });
    }
}