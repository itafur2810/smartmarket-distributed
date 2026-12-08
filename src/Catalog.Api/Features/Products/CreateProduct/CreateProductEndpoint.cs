using Catalog.Api.Domain.Entities;
using Catalog.Api.Infrastructure.Persistence;

namespace Catalog.Api.Features.Products.CreateProduct;

public static class CreateProductEndpoint
{
    public static void MapCreateProduct(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/products", async (
            CreateProductRequest request,
            CatalogDbContext context,
            CancellationToken cancellationToken) =>
        {
            var errors =
                new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                errors["name"] =
                    ["Product name is required."];
            }
            else if (request.Name.Trim().Length > 150)
            {
                errors["name"] =
                    ["Product name cannot exceed 150 characters."];
            }

            if (request.Description is null)
            {
                errors["description"] =
                    ["Product description is required."];
            }
            else if (request.Description.Trim().Length > 500)
            {
                errors["description"] =
                    ["Description cannot exceed 500 characters."];
            }

            if (request.Price <= 0 ||
                request.Price > 9999999999999999.99m ||
                decimal.Round(request.Price, 2) != request.Price)
            {
                errors["price"] =
                    ["Price must be positive and fit numeric(18,2)."];
            }

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Description = request.Description!.Trim(),
                Price = request.Price,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            context.Products.Add(product);

            await context.SaveChangesAsync(
                cancellationToken);

            return Results.Created(
                $"/api/products/{product.Id}",
                new
                {
                    product.Id,
                    product.Name,
                    product.Description,
                    product.Price,
                    product.IsActive
                });
        });
    }
}