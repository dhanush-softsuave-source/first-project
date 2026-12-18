using MonoToMicro.Catalog.Application.Features.Products.Commands;
using MonoToMicro.Catalog.Application.Features.Products.Queries;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Catalog.Domain.Exceptions;
using MonoToMicro.Contracts.DTOs;

namespace MonoToMicro.Catalog.API.Endpoints;

public static class CatalogEndpoints
{
    public static void MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Catalog");

        // 1. Get all products
        group.MapGet("/", async (int? categoryId, GetProductsHandler handler) =>
        {
            var products = await handler.HandleAsync(categoryId);
            return Results.Ok(products);
        })
        .WithName("GetProducts");

        // 2. Get product by ID
        group.MapGet("/{id:int}", async (int id, GetProductByIdHandler handler) =>
        {
            try
            {
                var product = await handler.HandleAsync(id);
                return Results.Ok(product);
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        })
        .WithName("GetProductById");

        // 3. Synchronous Stock Check endpoint
        group.MapPost("/check-stock", async (StockCheckRequest request, CheckStockHandler handler) =>
        {
            var response = await handler.HandleAsync(request);
            return Results.Ok(response);
        })
        .WithName("CheckStock");

        // 4. Stream product image from Azure Blob Storage
        group.MapGet("/{id:int}/image", async (int id, GetProductByIdHandler handler, IBlobStorageService blobService) =>
        {
            try
            {
                var product = await handler.HandleAsync(id);
                if (string.IsNullOrWhiteSpace(product.ImageBlobName))
                    return Results.NotFound();

                var blobResult = await blobService.GetImageAsync(product.ImageBlobName);
                if (blobResult == null)
                    return Results.NotFound();

                return Results.File(blobResult.Value.Content, blobResult.Value.ContentType);
            }
            catch (ProductNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .WithName("GetProductImage");

        // 5. Upload product image to Azure Blob Storage
        group.MapPost("/{id:int}/image", async (int id, IFormFile file, GetProductByIdHandler handler, ICatalogDbContext db, IBlobStorageService blobService) =>
        {
            try
            {
                var product = await handler.HandleAsync(id);
                var blobName = $"prod_{id}_{Path.GetFileName(file.FileName)}";
                using var stream = file.OpenReadStream();
                await blobService.UploadImageAsync(blobName, stream, file.ContentType);

                product.ImageBlobName = blobName;
                await db.SaveChangesAsync();

                return Results.Ok(new { ProductId = id, ImageBlobName = blobName });
            }
            catch (ProductNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .DisableAntiforgery()
        .WithName("UploadProductImage");
    }
}
