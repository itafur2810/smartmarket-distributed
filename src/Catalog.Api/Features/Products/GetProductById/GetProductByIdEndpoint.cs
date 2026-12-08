using Catalog.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Features.Products.GetProductById;

public static class GetProductByIdEndpoint
{
    public static void MapGetProductById(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products/{id:guid}", async (
            Guid id,
            CatalogDbContext context,
            CancellationToken cancellationToken) =>
        {
            var product = await context.Products
                .AsNoTracking()
                .Where(x => x.Id == id && x.IsActive)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Price,
                    x.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (product is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(product);
        });
    }
}