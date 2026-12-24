using MonoToMicro.Ordering.API.Endpoints;
using MonoToMicro.Ordering.API.Extensions;
using MonoToMicro.Ordering.API.Middleware;
using MonoToMicro.Ordering.Application;
using MonoToMicro.Ordering.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Clean Architecture layer registrations
builder.Services.AddOrderingApplication();
builder.Services.AddOrderingInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Ordering API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Map Endpoints
app.MapOrderingEndpoints();

// Initialize DB on startup
await app.InitializeDatabaseAsync();

app.Run();
