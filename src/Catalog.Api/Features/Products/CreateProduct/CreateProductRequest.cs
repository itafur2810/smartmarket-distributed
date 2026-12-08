namespace Catalog.Api.Features.Products.CreateProduct;

public sealed record CreateProductRequest(
    string Name,
    string Description,
    decimal Price
);