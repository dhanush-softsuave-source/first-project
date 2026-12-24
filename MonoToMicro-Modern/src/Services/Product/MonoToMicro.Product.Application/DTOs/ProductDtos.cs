using MonoToMicro.Product.Domain.Enums;

namespace MonoToMicro.Product.Application.DTOs;

public record CategoryResponse(int Id, string Name, string Description);

public record ProductResponse(
    int Id,
    string SkuNumber,
    string Title,
    string Description,
    decimal Price,
    decimal SalePrice,
    int Inventory,
    int CategoryId,
    string CategoryName,
    string ImageBlobName,
    string ImageUrl,
    ProductStatus Status,
    DateTime CreatedAtUtc);

public record CreateProductRequest(
    string SkuNumber,
    string Title,
    string Description,
    decimal Price,
    decimal SalePrice,
    int Inventory,
    int CategoryId,
    Stream? ImageStream,
    string? ImageFileName,
    string? ImageContentType,
    long ImageLength);

public record UpdateProductRequest(
    string Title,
    string Description,
    decimal Price,
    decimal SalePrice,
    int Inventory,
    int CategoryId);
