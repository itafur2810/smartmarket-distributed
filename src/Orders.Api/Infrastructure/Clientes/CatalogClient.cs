using System.Net;
namespace Orders.Api.Infrastructure.Clientes;

public sealed record CatalogProduct(
    Guid Id,
    string Name,
    decimal Price);

public sealed class CatalogClient(HttpClient http)
{
    public async Task<CatalogProduct?> GetAsync(Guid id, CancellationToken ct)
    {
        using var response = await http.GetAsync(
            $"/api/products/{id}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<CatalogProduct>(
                cancellationToken: ct)
            ?? throw new InvalidDataException(
                "Empty catalog response");
    }
}
