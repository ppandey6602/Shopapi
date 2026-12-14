using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public interface IWarehouseService
{
    Task<IEnumerable<ProductInventoryDto>> GetAllProductsAsync();
    Task<ProductInventoryDto?> GetProductBySkuAsync(string sku);
    Task<ServiceResult> AddProductAsync(CreateProductRequest req);
    Task<ServiceResult> UpdateProductAsync(string sku, UpdateProductRequest req);
    Task<ServiceResult> DeleteProductAsync(string sku);
}

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseData _data;

    public WarehouseService(IWarehouseData data)
    {
        _data = data;
    }

    public async Task<IEnumerable<ProductInventoryDto>> GetAllProductsAsync()
    {
        return await _data.GetAllAsync();
    }

    public async Task<ProductInventoryDto?> GetProductBySkuAsync(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku)) return null;
        return await _data.GetBySkuAsync(sku.Trim().ToUpperInvariant());
    }

    public async Task<ServiceResult> AddProductAsync(CreateProductRequest req)
    {
        // Business Rule 1: Validation
        if (string.IsNullOrWhiteSpace(req.SKU))
            return ServiceResult.Fail("SKU is required.");
        if (string.IsNullOrWhiteSpace(req.ItemName))
            return ServiceResult.Fail("ItemName is required.");
        if (req.Price < 0)
            return ServiceResult.Fail("Price cannot be negative.");
        if (req.Qty < 0)
            return ServiceResult.Fail("Quantity cannot be negative.");

        // Business Rule 2: Uniqueness check
        var existing = await _data.GetBySkuAsync(req.SKU.Trim().ToUpperInvariant());
        if (existing is not null)
            return ServiceResult.Fail($"Product with SKU '{req.SKU}' already exists.");

        var normalizedReq = req with { SKU = req.SKU.Trim().ToUpperInvariant() };
        await _data.CreateAsync(normalizedReq);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateProductAsync(string sku, UpdateProductRequest req)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return ServiceResult.Fail("SKU cannot be empty.");
        if (req.Price < 0)
            return ServiceResult.Fail("Price cannot be negative.");
        if (req.Qty < 0)
            return ServiceResult.Fail("Quantity cannot be negative.");

        string normalizedSku = sku.Trim().ToUpperInvariant();
        int affected = await _data.UpdateAsync(normalizedSku, req);

        return affected > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail($"Product with SKU '{sku}' not found.");
    }

    public async Task<ServiceResult> DeleteProductAsync(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return ServiceResult.Fail("SKU cannot be empty.");

        string normalizedSku = sku.Trim().ToUpperInvariant();
        int affected = await _data.DeleteAsync(normalizedSku);

        return affected > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail($"Product with SKU '{sku}' does not exist.");
    }
}