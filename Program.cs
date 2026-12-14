using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. CORS Configuration
const string corsPolicyName = "AllowAngular";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. DI Layer Registrations
builder.Services.AddScoped<IWarehouseData, WarehouseData>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();

var app = builder.Build();

app.UseCors(corsPolicyName);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------------------------------------------------------------------
// Presentation Endpoints
// ----------------------------------------------------------------------------

var productGroup = app.MapGroup("/api/products");

productGroup.MapGet("/", async (IWarehouseService service) =>
{
    var items = await service.GetAllProductsAsync();
    return Results.Ok(items);
});

productGroup.MapGet("/{sku}", async (string sku, IWarehouseService service) =>
{
    var item = await service.GetProductBySkuAsync(sku);
    return item is not null
        ? Results.Ok(item)
        : Results.NotFound(new { message = $"SKU '{sku}' not found." });
});

productGroup.MapPost("/", async (CreateProductRequest req, IWarehouseService service) =>
{
    var result = await service.AddProductAsync(req);
    return result.Success
        ? Results.Created($"/api/products/{req.SKU}", req)
        : Results.BadRequest(new { error = result.ErrorMessage });
});

productGroup.MapPut("/{sku}", async (string sku, UpdateProductRequest req, IWarehouseService service) =>
{
    var result = await service.UpdateProductAsync(sku, req);
    return result.Success
        ? Results.Ok(new { message = $"SKU '{sku}' updated successfully." })
        : Results.NotFound(new { error = result.ErrorMessage });
});

productGroup.MapDelete("/{sku}", async (string sku, IWarehouseService service) =>
{
    var result = await service.DeleteProductAsync(sku);
    return result.Success
        ? Results.Ok(new { message = $"SKU '{sku}' deleted successfully." })
        : Results.NotFound(new { error = result.ErrorMessage });
});
app.Run();

public partial class Program { }
