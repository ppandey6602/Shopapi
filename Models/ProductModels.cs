namespace ShopApi.Models;

public record ProductInventoryDto(string SKU, string ItemName, int Price, string Shelf, int Qty);
public record CreateProductRequest(string SKU, string ItemName, int Price, string Shelf, int Qty);
public record UpdateProductRequest(int Price, string Shelf, int Qty);
