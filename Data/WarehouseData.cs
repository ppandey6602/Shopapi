using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using ShopApi.Models;

namespace ShopApi.Data;

public interface IWarehouseData
{
    Task<IEnumerable<ProductInventoryDto>> GetAllAsync();
    Task<ProductInventoryDto?> GetBySkuAsync(string sku);
    Task CreateAsync(CreateProductRequest req);
    Task<int> UpdateAsync(string sku, UpdateProductRequest req);
    Task<int> DeleteAsync(string sku);
}

public class WarehouseData : IWarehouseData
{
    private readonly string _connectionString;

    public WarehouseData(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqlConnection CreateConnection() => new(_connectionString);

    public async Task<IEnumerable<ProductInventoryDto>> GetAllAsync()
    {
        using var db = CreateConnection();
        const string sql = @"
            SELECT p.SKU, p.ItemName, p.Price, i.Shelf, i.Qty
            FROM Products p
            JOIN Inventory i ON p.SKU = i.SKU";

        return await db.QueryAsync<ProductInventoryDto>(sql);
    }

    public async Task<ProductInventoryDto?> GetBySkuAsync(string sku)
    {
        using var db = CreateConnection();
        const string sql = @"
            SELECT p.SKU, p.ItemName, p.Price, i.Shelf, i.Qty
            FROM Products p
            JOIN Inventory i ON p.SKU = i.SKU
            WHERE p.SKU = @Sku";

        return await db.QuerySingleOrDefaultAsync<ProductInventoryDto>(sql, new { Sku = sku });
    }

    public async Task CreateAsync(CreateProductRequest req)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        using var tx = db.BeginTransaction();

        try
        {
            await db.ExecuteAsync(
                "INSERT INTO Products (SKU, ItemName, Price) VALUES (@SKU, @ItemName, @Price)",
                new { req.SKU, req.ItemName, req.Price }, tx);

            await db.ExecuteAsync(
                "INSERT INTO Inventory (SKU, Shelf, Qty) VALUES (@SKU, @Shelf, @Qty)",
                new { req.SKU, req.Shelf, req.Qty }, tx);

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<int> UpdateAsync(string sku, UpdateProductRequest req)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        using var tx = db.BeginTransaction();

        try
        {
            int pRows = await db.ExecuteAsync(
                "UPDATE Products SET Price = @Price WHERE SKU = @SKU",
                new { Price = req.Price, SKU = sku }, tx);

            int iRows = await db.ExecuteAsync(
                "UPDATE Inventory SET Qty = @Qty, Shelf = @Shelf WHERE SKU = @SKU",
                new { Qty = req.Qty, Shelf = req.Shelf, SKU = sku }, tx);

            tx.Commit();
            return pRows;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<int> DeleteAsync(string sku)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        using var tx = db.BeginTransaction();

        try
        {
            // Phase 1: Child Table
            await db.ExecuteAsync("DELETE FROM Inventory WHERE SKU = @SKU", new { SKU = sku }, tx);
            // Phase 2: Parent Table
            int rows = await db.ExecuteAsync("DELETE FROM Products WHERE SKU = @SKU", new { SKU = sku }, tx);

            tx.Commit();
            return rows;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}