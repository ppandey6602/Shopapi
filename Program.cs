using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Swagger UI Setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Wire Up 3 Tiers via Dependency Injection
builder.Services.AddScoped<IWarehouseData, WarehouseData>();       // Tier 3
builder.Services.AddScoped<IWarehouseService, WarehouseService>(); // Tier 2

var app = builder.Build();

// 3. Enable Swagger in Development Mode
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------------------------------------------------------------------
// Tier 1 HTTP Route Endpoints (Delegates strictly to Tier 2: IWarehouseService)
// ----------------------------------------------------------------------------

// [R] READ ALL
app.MapGet("/api/products", async (IWarehouseService service) =>
{
    var items = await service.GetAllProductsAsync();
    return Results.Ok(items);
});

// [R] READ ONE
app.MapGet("/api/products/{sku}", async (string sku, IWarehouseService service) =>
{
    var item = await service.GetProductBySkuAsync(sku);
    return item is not null 
        ? Results.Ok(item) 
        : Results.NotFound(new { message = $"SKU '{sku}' not found." });
});

// [C] CREATE
app.MapPost("/api/products", async (CreateProductRequest req, IWarehouseService service) =>
{
    try
    {
        await service.AddProductAsync(req);
        return Results.Created($"/api/products/{req.SKU}", req);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// [U] UPDATE
app.MapPut("/api/products/{sku}", async (string sku, UpdateProductRequest req, IWarehouseService service) =>
{
    try
    {
        await service.UpdateProductAsync(sku, req);
        return Results.Ok(new { message = $"SKU '{sku}' updated successfully." });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// [D] DELETE
app.MapDelete("/api/products/{sku}", async (string sku, IWarehouseService service) =>
{
    try
    {
        bool deleted = await service.DeleteProductAsync(sku);
        return deleted 
            ? Results.Ok(new { message = $"SKU '{sku}' deleted successfully." }) 
            : Results.NotFound(new { message = $"SKU '{sku}' does not exist." });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();
