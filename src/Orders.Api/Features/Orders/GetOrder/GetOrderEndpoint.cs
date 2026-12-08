using Microsoft.EntityFrameworkCore;
using Orders.Api.Features.Orders.Common;
using Orders.Api.Infrastructure.Persistence;

namespace Orders.Api.Features.Orders.GetOrder;

public static class GetOrderEndpoint
{
    public static void MapGetOrder(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders/{id:guid}", async (
            Guid id,
            OrdersDbContext context,
            CancellationToken cancellationToken) =>
        {
            var order = await context.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

            if (order is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(
                order.ToResponse());
        });
    }
}