using MonoToMicro.Contracts.DTOs;

namespace MonoToMicro.Ordering.Application.Interfaces;

public interface ICatalogServiceClient
{
    Task<StockCheckResponse?> CheckStockAsync(List<StockItemRequest> items);
}
