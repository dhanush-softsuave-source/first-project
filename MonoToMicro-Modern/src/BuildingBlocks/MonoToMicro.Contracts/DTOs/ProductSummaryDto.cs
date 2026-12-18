namespace MonoToMicro.Contracts.DTOs;

public record ProductSummaryDto(
    int ProductId,
    string SkuNumber,
    string Title,
    decimal Price,
    int Inventory,
    string? ImageUrl);
