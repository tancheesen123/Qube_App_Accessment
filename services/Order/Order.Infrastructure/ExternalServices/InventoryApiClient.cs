using System.Net.Http.Json;
using Order.Core.Application.Common.Interfaces.ExternalServices;

namespace Order.Infrastructure.ExternalServices;

public class InventoryApiClient : IInventoryApiClient
{
    private readonly HttpClient _httpClient;

    public InventoryApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> TryDecrementStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/inventory/decrement",
            new { productId, quantity },
            cancellationToken);

        return response.IsSuccessStatusCode;
    }

    public async Task IncrementStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
    {
        await _httpClient.PostAsJsonAsync(
            "api/inventory/increment",
            new { productId, quantity },
            cancellationToken);
    }
}
