using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public interface IWarehouseService
{
    Task<IEnumerable<ProductInventoryDto>> GetAllProductsAsync();
    Task<ProductInventoryDto?> GetProductBySkuAsync(string sku);
    Task AddProductAsync(CreateProductRequest req);
    Task UpdateProductAsync(string sku, UpdateProductRequest req);
    Task<bool> DeleteProductAsync(string sku);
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
        return await _data.GetBySkuAsync(sku);
    }

    public async Task AddProductAsync(CreateProductRequest req)
    {
        await _data.CreateAsync(req);
    }

    public async Task UpdateProductAsync(string sku, UpdateProductRequest req)
    {
        await _data.UpdateAsync(sku, req);
    }

    public async Task<bool> DeleteProductAsync(string sku)
    {
        int rowsAffected = await _data.DeleteAsync(sku);
        return rowsAffected > 0;
    }
}
