using Xunit;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

public class WarehouseServiceTests
{
    [Fact]
    public async Task DeleteProductAsync_WhenRowIsDeleted_ReturnsTrue()
    {
        // 1. Arrange: supply our fake data dependency configured to return 1 row affected
        var fakeData = new FakeWarehouseData { RowsAffectedOnDelete = 1 };
        var service = new WarehouseService(fakeData);

        // 2. Act: call the method under test
        bool result = await service.DeleteProductAsync("SKU-100");

        // 3. Assert: verify the business logic (rowsAffected > 0) returns true
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteProductAsync_WhenNoRowFound_ReturnsFalse()
    {
        // 1. Arrange: fake returns 0 rows affected
        var fakeData = new FakeWarehouseData { RowsAffectedOnDelete = 0 };
        var service = new WarehouseService(fakeData);

        // 2. Act
        bool result = await service.DeleteProductAsync("NON-EXISTENT-SKU");

        // 3. Assert
        Assert.False(result);
    }
}

// ----------------------------------------------------------------------------
// Simple in-memory fake for IWarehouseData (no external mocking library needed)
// ----------------------------------------------------------------------------
internal class FakeWarehouseData : IWarehouseData
{
    public int RowsAffectedOnDelete { get; set; } = 1;

    public Task<int> DeleteAsync(string sku) => Task.FromResult(RowsAffectedOnDelete);

    // Dummy implementations to satisfy the interface:
    public Task<IEnumerable<ProductInventoryDto>> GetAllAsync() => Task.FromResult<IEnumerable<ProductInventoryDto>>([]);
    public Task<ProductInventoryDto?> GetBySkuAsync(string sku) => Task.FromResult<ProductInventoryDto?>(null);
    public Task CreateAsync(CreateProductRequest req) => Task.CompletedTask;
    public Task UpdateAsync(string sku, UpdateProductRequest req) => Task.CompletedTask;
}