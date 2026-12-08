using Catalog.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Features.Products.GetProducts;

public static class GetProductsEndpoint
{
    public static void MapGetProducts(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (
            CatalogDbContext context,
            CancellationToken cancellationToken) =>
        {
            var products = await context.Products
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Price,
                    x.IsActive
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(products);
        });
    }
}