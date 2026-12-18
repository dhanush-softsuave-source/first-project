namespace MonoToMicro.Contracts.DTOs;

public record StockCheckRequest(List<StockItemRequest> Items);

public record StockItemRequest(int ProductId, int Quantity);

public record StockCheckResponse(bool IsAvailable, List<StockItemResult> Results);

public record StockItemResult(int ProductId, bool InStock, int AvailableQuantity);
