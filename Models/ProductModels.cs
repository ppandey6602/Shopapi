namespace ShopApi.Models;

// Data Transfer Objects
public record ProductInventoryDto(string SKU, string ItemName, int Price, string Shelf, int Qty);
public record CreateProductRequest(string SKU, string ItemName, int Price, string Shelf, int Qty);
public record UpdateProductRequest(int Price, string Shelf, int Qty);

// Service Result Pattern (prevents leaky exceptions across layers)
public record ServiceResult(bool Success, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string message) => new(false, message);
}

public record ServiceResult<T>(bool Success, T? Data, string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T data) => new(true, data);
    public static ServiceResult<T> Fail(string message) => new(false, default, message);
}