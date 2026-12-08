using Microsoft.EntityFrameworkCore;
using Orders.Api.Domain.Enums;
using Orders.Api.Features.Orders.Common;
using Orders.Api.Infrastructure.Persistence;

namespace Orders.Api.Features.Orders.GetOrders;

public static class GetOrdersEndpoint
{
    public static void MapGetOrders(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders", async (
            OrdersDbContext context,
            CancellationToken cancellationToken,
            string? customerId = null,
            OrderStatus? status = null,
            int page = 1,
            int pageSize = 10) =>
        {
            if (page < 1 || page > 1000000 ||
                pageSize < 1 || pageSize > 100)
            {
                return Results.BadRequest(new
                {
                    Message = "Invalid pagination parameters."
                });
            }

            if (status.HasValue &&
                !Enum.IsDefined(status.Value))
            {
                return Results.BadRequest(new
                {
                    Message = "Invalid order status."
                });
            }

            var query = context.Orders
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(customerId))
            {
                var normalizedCustomerId =
                    customerId.Trim();

                query = query.Where(
                    x => x.CustomerId ==
                         normalizedCustomerId);
            }

            if (status.HasValue)
            {
                query = query.Where(
                    x => x.Status == status.Value);
            }

            var totalCount = await query.CountAsync(
                cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new OrderSummaryResponse(
                    x.Id,
                    x.CustomerId,
                    x.Total,
                    x.Status,
                    x.CreatedAt,
                    x.Items.Count
                ))
                .ToListAsync(cancellationToken);

            var response =
                new PagedResponse<OrderSummaryResponse>(
                    items,
                    page,
                    pageSize,
                    totalCount
                );

            return Results.Ok(response);
        });
    }
}