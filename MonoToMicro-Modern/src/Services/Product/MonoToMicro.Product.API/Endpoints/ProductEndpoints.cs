using Microsoft.AspNetCore.Mvc;
using MonoToMicro.Contracts.DTOs;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Product.Application.DTOs;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Domain.Exceptions;

namespace MonoToMicro.Product.API.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var categoryGroup = app.MapGroup("/api/categories").WithTags("Categories");

        categoryGroup.MapGet("/", async (IProductService productService, CancellationToken ct) =>
            Results.Ok(await productService.GetCategoriesAsync(ct)))
            .WithName("GetCategories");

        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (int? categoryId, IProductService productService, CancellationToken ct) =>
            Results.Ok(await productService.GetAllAsync(categoryId, ct)))
            .WithName("GetProducts");

        group.MapGet("/{id:int}", async (int id, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await productService.GetByIdAsync(id, ct));
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        })
        .WithName("GetProductById");

        group.MapPost("/", async (
            [FromForm] string skuNumber,
            [FromForm] string title,
            [FromForm] string description,
            [FromForm] decimal price,
            [FromForm] decimal salePrice,
            [FromForm] int inventory,
            [FromForm] int categoryId,
            IFormFile? image,
            IProductService productService,
            CancellationToken ct) =>
        {
            try
            {
                await using var imageStream = image?.OpenReadStream();
                var request = new CreateProductRequest(
                    skuNumber,
                    title,
                    description,
                    price,
                    salePrice,
                    inventory,
                    categoryId,
                    imageStream,
                    image?.FileName,
                    image?.ContentType,
                    image?.Length ?? 0);

                var created = await productService.CreateAsync(request, ct);
                return Results.Created($"/api/products/{created.Id}", created);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { Error = ex.Message });
            }
        })
        .DisableAntiforgery()
        .WithName("CreateProduct");

        group.MapGet("/{id:int}/image", async (int id, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                var imageResult = await productService.GetImageAsync(id, ct);
                if (imageResult is null)
                    return Results.NotFound(new { Error = "Product image not found." });

                return Results.File(imageResult.Value.Content, imageResult.Value.ContentType);
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        })
        .WithName("GetProductImage");

        group.MapPut("/{id:int}", async (int id, UpdateProductRequest request, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await productService.UpdateAsync(id, request, ct));
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
        })
        .WithName("UpdateProduct");

        group.MapDelete("/{id:int}", async (int id, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                await productService.DeleteAsync(id, ct);
                return Results.NoContent();
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        })
        .WithName("DeleteProduct");

        // Authoritative stock check (returns snapshot data for Ordering)
        group.MapPost("/check-stock", async (StockCheckRequest request, IProductService productService, CancellationToken ct) =>
            Results.Ok(await productService.CheckStockAsync(request, ct)))
            .WithName("CheckProductStock");

        // Idempotent inventory deduction
        group.MapPost("/deduct-stock", async (OrderPlacedEvent orderPlacedEvent, IProductService productService, CancellationToken ct) =>
        {
            var processed = await productService.DeductStockForEventAsync(orderPlacedEvent, ct);
            return Results.Ok(new
            {
                EventId = orderPlacedEvent.EventId,
                OrderId = orderPlacedEvent.OrderId,
                Processed = processed,
                Message = processed ? "Stock deducted." : "Duplicate event skipped."
            });
        })
        .WithName("DeductProductStock");

        // Dynamic category-specific specs & vehicle fitment
        group.MapGet("/{id:int}/specs", async (int id, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                var specs = await productService.GetSpecsAsync(id, ct);
                return specs is not null ? Results.Ok(specs) : Results.NotFound(new { Error = "Specs not found for this product." });
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
        })
        .WithName("GetProductSpecs");

        group.MapPut("/{id:int}/specs", async (int id, UpsertProductSpecRequest request, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await productService.UpsertSpecsAsync(id, request, ct));
            }
            catch (ProductNotFoundException ex)
            {
                return Results.NotFound(new { Error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
        })
        .WithName("UpsertProductSpecs");

        group.MapGet("/fitment", async (string make, string model, int year, IProductService productService, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await productService.FindByVehicleAsync(make, model, year, ct));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
        })
        .WithName("FindProductsByVehicle");
    }
}
