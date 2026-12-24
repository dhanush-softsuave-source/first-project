using MonoToMicro.Contracts.DTOs;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Product.Application.DTOs;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Domain.Enums;
using MonoToMicro.Product.Domain.Exceptions;
using ProductEntity = MonoToMicro.Product.Domain.Entities.Product;

namespace MonoToMicro.Product.Application.Services;

public class ProductService : IProductService
{
    private const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "image/gif"
    };

    private readonly IProductRepository _productRepository;
    private readonly IProductSpecRepository _specRepository;
    private readonly IImageStorageService _imageStorageService;

    public ProductService(
        IProductRepository productRepository,
        IProductSpecRepository specRepository,
        IImageStorageService imageStorageService)
    {
        _productRepository = productRepository;
        _specRepository = specRepository;
        _imageStorageService = imageStorageService;
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await _productRepository.GetCategoriesAsync(ct);
        return categories.Select(c => new CategoryResponse(c.Id, c.Name, c.Description)).ToList();
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(int? categoryId = null, CancellationToken ct = default)
    {
        var products = await _productRepository.GetAllAsync(categoryId, ct);
        return products.Select(ToResponse).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct)
            ?? throw new ProductNotFoundException(id);

        return ToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var extension = ValidateImageAndGetExtension(request);

        var category = await _productRepository.GetCategoryByIdAsync(request.CategoryId, ct)
            ?? throw new ArgumentException($"Category with ID {request.CategoryId} was not found.");

        var sku = request.SkuNumber.Trim().ToUpperInvariant();
        if (await _productRepository.ExistsBySkuAsync(sku, ct))
            throw new InvalidOperationException($"A product with SKU '{sku}' already exists.");

        var blobName = $"prod_{sku.ToLowerInvariant()}_{Guid.NewGuid():N}{extension}";
        var contentType = request.ImageContentType!.Trim();

        await _imageStorageService.UploadImageAsync(blobName, request.ImageStream!, contentType, ct);

        var inventory = Math.Max(0, request.Inventory);
        var product = new ProductEntity
        {
            SkuNumber = sku,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            SalePrice = request.SalePrice,
            Inventory = inventory,
            CategoryId = category.Id,
            ImageBlobName = blobName,
            Status = inventory == 0 ? ProductStatus.OutOfStock : ProductStatus.Active
        };

        try
        {
            var created = await _productRepository.AddAsync(product, ct);
            created.Category = category;
            return ToResponse(created);
        }
        catch
        {
            await _imageStorageService.DeleteImageAsync(blobName, ct);
            throw;
        }
    }

    public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct)
            ?? throw new ProductNotFoundException(id);

        var category = await _productRepository.GetCategoryByIdAsync(request.CategoryId, ct)
            ?? throw new ArgumentException($"Category with ID {request.CategoryId} was not found.");

        product.UpdateDetails(
            request.Title.Trim(),
            request.Description.Trim(),
            request.Price,
            request.SalePrice,
            request.Inventory,
            category.Id);

        product.Category = category;
        await _productRepository.UpdateAsync(product, ct);
        return ToResponse(product);
    }

    public async Task<(Stream Content, string ContentType)?> GetImageAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct)
            ?? throw new ProductNotFoundException(id);

        if (string.IsNullOrWhiteSpace(product.ImageBlobName))
            return null;

        return await _imageStorageService.GetImageAsync(product.ImageBlobName, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(id, ct)
            ?? throw new ProductNotFoundException(id);

        await _productRepository.DeleteAsync(product, ct);

        if (!string.IsNullOrWhiteSpace(product.ImageBlobName))
        {
            await _imageStorageService.DeleteImageAsync(product.ImageBlobName, ct);
        }
    }

    public async Task<StockCheckResponse> CheckStockAsync(StockCheckRequest request, CancellationToken ct = default)
    {
        var requestedIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _productRepository.GetByIdsAsync(requestedIds, ct);
        var productMap = products.ToDictionary(p => p.Id);

        var results = new List<StockItemResult>(request.Items.Count);
        var allAvailable = true;

        foreach (var item in request.Items)
        {
            if (!productMap.TryGetValue(item.ProductId, out var product) || product.Inventory < item.Quantity)
            {
                allAvailable = false;
                results.Add(new StockItemResult(
                    item.ProductId,
                    InStock: false,
                    AvailableQuantity: product?.Inventory ?? 0,
                    SkuNumber: product?.SkuNumber,
                    Title: product?.Title,
                    CurrentUnitPrice: product is null ? null : (product.SalePrice > 0 ? product.SalePrice : product.Price),
                    ImageBlobName: product?.ImageBlobName));
            }
            else
            {
                results.Add(new StockItemResult(
                    item.ProductId,
                    InStock: true,
                    AvailableQuantity: product.Inventory,
                    SkuNumber: product.SkuNumber,
                    Title: product.Title,
                    CurrentUnitPrice: product.SalePrice > 0 ? product.SalePrice : product.Price,
                    ImageBlobName: product.ImageBlobName));
            }
        }

        return new StockCheckResponse(allAvailable, results);
    }

    public Task<bool> DeductStockForEventAsync(OrderPlacedEvent orderPlacedEvent, CancellationToken ct = default) =>
        _productRepository.TryDeductStockForEventAsync(orderPlacedEvent, ct);

    public async Task<ProductSpecDocument?> GetSpecsAsync(int productId, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, ct)
            ?? throw new ProductNotFoundException(productId);

        return await _specRepository.GetBySkuAsync(product.SkuNumber, product.CategoryId.ToString(), ct);
    }

    public async Task<ProductSpecDocument> UpsertSpecsAsync(int productId, UpsertProductSpecRequest request, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, ct)
            ?? throw new ProductNotFoundException(productId);

        var doc = new ProductSpecDocument(
            product.SkuNumber,
            product.CategoryId.ToString(),
            request.Specs ?? new Dictionary<string, object?>(),
            request.CompatibleVehicles ?? [],
            DateTime.UtcNow);

        return await _specRepository.UpsertAsync(doc, ct);
    }

    public Task<IReadOnlyList<ProductSpecDocument>> FindByVehicleAsync(string make, string model, int year, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model) || year < 1900 || year > 2100)
            throw new ArgumentException("Valid vehicle make, model, and year are required.");

        return _specRepository.FindByVehicleAsync(make.Trim(), model.Trim(), year, ct);
    }

    private static string ValidateImageAndGetExtension(CreateProductRequest request)
    {
        if (request.ImageStream is null || request.ImageLength <= 0 || string.IsNullOrWhiteSpace(request.ImageFileName))
            throw new ArgumentException("Product image is required.");

        if (request.ImageLength > MaxImageSizeBytes)
            throw new ArgumentException("Product image must be 5 MB or smaller.");

        var extension = Path.GetExtension(request.ImageFileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            throw new ArgumentException("Only .jpg, .jpeg, .png, .webp, and .gif images are allowed.");

        if (string.IsNullOrWhiteSpace(request.ImageContentType) || !AllowedContentTypes.Contains(request.ImageContentType.Trim()))
            throw new ArgumentException("Invalid image content type. Allowed: image/jpeg, image/png, image/webp, image/gif.");

        return extension.ToLowerInvariant();
    }

    private static ProductResponse ToResponse(ProductEntity p) =>
        new(
            p.Id,
            p.SkuNumber,
            p.Title,
            p.Description,
            p.Price,
            p.SalePrice,
            p.Inventory,
            p.CategoryId,
            p.Category?.Name ?? string.Empty,
            p.ImageBlobName,
            $"/api/products/{p.Id}/image",
            p.Status,
            p.CreatedAtUtc);
}
