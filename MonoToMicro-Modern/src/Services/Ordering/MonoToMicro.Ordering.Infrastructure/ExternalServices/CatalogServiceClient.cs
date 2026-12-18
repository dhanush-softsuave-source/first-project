using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using MonoToMicro.Contracts.DTOs;
using MonoToMicro.Ordering.Application.Interfaces;

namespace MonoToMicro.Ordering.Infrastructure.ExternalServices;

public class CatalogServiceClient : ICatalogServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CatalogServiceClient> _logger;

    public CatalogServiceClient(HttpClient httpClient, ILogger<CatalogServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<StockCheckResponse?> CheckStockAsync(List<StockItemRequest> items)
    {
        try
        {
            var request = new StockCheckRequest(items);
            var response = await _httpClient.PostAsJsonAsync("/api/products/check-stock", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<StockCheckResponse>();
            }

            _logger.LogWarning("Catalog service returned non-success status: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to call Catalog service for stock verification.");
            return null;
        }
    }
}
