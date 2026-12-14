using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShopApi.Models;

namespace ShopApi.Tests.Models;

[TestClass]
public class ProductModelsTests
{
    [TestMethod]
    [DataRow("SKU01", "Butter", 45, "C1", 25)]
    [DataRow("SKU02", "Cheese", 60, "C2", 10)]
    public void ProductInventoryDto_RecordEquality_ReturnsTrueForMatchingProperties(
        string sku, string itemName, int price, string shelf, int qty)
    {
        var item1 = new ProductInventoryDto(sku, itemName, price, shelf, qty);
        var item2 = new ProductInventoryDto(sku, itemName, price, shelf, qty);

        Assert.AreEqual(item1, item2);
        Assert.IsTrue(item1 == item2);
    }

    [TestMethod]
    [DataRow("  MILK  ", "MILK", "Whole Milk", 30, "A1", 10)]
    [DataRow("  BREAD  ", "BREAD", "White Bread", 20, "B2", 5)]
    public void CreateProductRequest_WithExpression_TrimsSkuCorrectly(
        string inputSku, string expectedSku, string itemName, int price, string shelf, int qty)
    {
        var original = new CreateProductRequest(inputSku, itemName, price, shelf, qty);
        var modified = original with { SKU = original.SKU.Trim() };

        Assert.AreEqual(expectedSku, modified.SKU);
        Assert.AreEqual(itemName, modified.ItemName);
    }
}