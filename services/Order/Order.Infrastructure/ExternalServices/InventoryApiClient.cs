using System.Net;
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

    public async Task<StockInfo?> GetStockAsync(Guid productId, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync($"api/inventory/{productId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<StockInfo>(cancellationToken);
    }
}
