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
}

app.UseHttpsRedirection();

// Map Endpoints
app.MapCatalogEndpoints();

// Initialize DB and Blob Container on startup
await app.InitializeDatabaseAndStorageAsync();

app.Run();
