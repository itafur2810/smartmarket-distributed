namespace Orders.Api.Features.Orders.CreateOrder;

public static class CreateOrderEndpoint
{
    public static void MapCreateOrder(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders", async (
            CreateOrderRequest request,
            CreateOrderService service,
            CancellationToken cancellationToken) =>
        {
            var errors =
                CreateOrderValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var order = await service.ExecuteAsync(
                request,
                cancellationToken);

            return Results.Created(
                $"/api/orders/{order.Id}",
                order);
        });
    }
}