using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests.Services;

[TestClass]
public class WarehouseServiceTests
{
    private Mock<IWarehouseData> _mockData = null!;
    private WarehouseService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockData = new Mock<IWarehouseData>();
        _service = new WarehouseService(_mockData.Object);
    }

    #region Create Tests

    [TestMethod]
    [DataRow("", "Bread", 20, "A1", 10)]           // Empty SKU
    [DataRow("   ", "Bread", 20, "A1", 10)]        // Whitespace SKU
    public async Task AddProduct_InvalidSku_ReturnsFailureResult(
        string sku, string itemName, int price, string shelf, int qty)
    {
        var request = new CreateProductRequest(sku, itemName, price, shelf, qty);
        var result = await _service.AddProductAsync(request);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.ErrorMessage);
    }

    [TestMethod]
    [DataRow("SKU01", "Milk", -5, "A1", 10)]       // Negative Price
    [DataRow("SKU02", "Milk", 25, "A1", -1)]       // Negative Qty
    public async Task AddProduct_NegativeValues_ReturnsFailureResult(
        string sku, string itemName, int price, string shelf, int qty)
    {
        var request = new CreateProductRequest(sku, itemName, price, shelf, qty);
        var result = await _service.AddProductAsync(request);

        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.ErrorMessage);
    }

    [TestMethod]
    [DataRow("  BUTTER  ", "Butter", 45, "C1", 20, "BUTTER")]
    public async Task AddProduct_ValidInput_NormalizesSkuAndReturnsSuccess(
        string rawSku, string itemName, int price, string shelf, int qty, string expectedSku)
    {
        var request = new CreateProductRequest(rawSku, itemName, price, shelf, qty);
        _mockData.Setup(d => d.GetBySkuAsync(expectedSku)).ReturnsAsync((ProductInventoryDto?)null);
        _mockData.Setup(d => d.CreateAsync(It.IsAny<CreateProductRequest>())).Returns(Task.CompletedTask);

        var result = await _service.AddProductAsync(request);

        Assert.IsTrue(result.Success);
        _mockData.Verify(d => d.CreateAsync(
            It.Is<CreateProductRequest>(r => r.SKU == expectedSku)), Times.Once);
    }

    #endregion

    #region Update & Delete Tests

    [TestMethod]
    [DataRow("MILK", 32, "A1", 20, 1, true)]    // 1 row updated in DB -> Success
    [DataRow("NONE", 50, "C3", 0, 0, false)]   // 0 rows updated in DB -> Fail
    public async Task UpdateProduct_ReturnsExpectedServiceResult(
        string sku, int price, string shelf, int qty, int dbAffectedRows, bool expectedSuccess)
    {
        var request = new UpdateProductRequest(price, shelf, qty);
        _mockData.Setup(d => d.UpdateAsync(sku, request)).ReturnsAsync(dbAffectedRows);

        var result = await _service.UpdateProductAsync(sku, request);

        Assert.AreEqual(expectedSuccess, result.Success);
    }

    [TestMethod]
    [DataRow("NAMKEEN", 1, true)]               // 1 row deleted -> Success
    [DataRow("NOTFOUND", 0, false)]            // 0 rows deleted -> Fail
    public async Task DeleteProduct_ReturnsExpectedServiceResult(
        string sku, int dbAffectedRows, bool expectedSuccess)
    {
        _mockData.Setup(d => d.DeleteAsync(sku)).ReturnsAsync(dbAffectedRows);

        var result = await _service.DeleteProductAsync(sku);

        Assert.AreEqual(expectedSuccess, result.Success);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public async Task GetProductBySku_WhitespaceOrEmpty_ReturnsNullWithoutCallingDal(string emptySku)
    {
        var result = await _service.GetProductBySkuAsync(emptySku);

        Assert.IsNull(result);
        _mockData.Verify(d => d.GetBySkuAsync(It.IsAny<string>()), Times.Never);
    }

    #endregion
}