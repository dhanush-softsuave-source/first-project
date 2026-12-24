// NOTE: MonoToMicro.Product.API (https://localhost:7400) is now the single authoritative
// product/catalog service for Ordering. This service is retained temporarily for backwards
// compatibility with existing Catalog tests and Azure Blob/Service Bus experiments.
using MonoToMicro.Catalog.API.Endpoints;
using MonoToMicro.Catalog.API.Extensions;
using MonoToMicro.Catalog.API.Middleware;
using MonoToMicro.Catalog.Application;
using MonoToMicro.Catalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Clean Architecture layer registrations
builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Catalog API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Map Endpoints
app.MapCatalogEndpoints();

// Initialize DB and Blob Container on startup
await app.InitializeDatabaseAndStorageAsync();

app.Run();
