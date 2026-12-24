using MonoToMicro.Product.API.Endpoints;
using MonoToMicro.Product.API.Extensions;
using MonoToMicro.Product.API.Middleware;
using MonoToMicro.Product.Application;
using MonoToMicro.Product.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProductApplication();
builder.Services.AddProductInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Product API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.MapProductEndpoints();

await app.InitializeDatabaseAndStorageAsync();

app.Run();
