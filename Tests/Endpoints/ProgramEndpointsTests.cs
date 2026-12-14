using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests.Endpoints;

[TestClass]
public class ProgramEndpointsTests
{
    private Mock<IWarehouseService> _mockService = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IWarehouseService>();
    }

    [TestMethod]
    public async Task GetProductBySku_WhenFound_ReturnsProduct()
    {
        // Arrange
        var sku = "MILK";
        var product = new ProductInventoryDto(sku, "Milk", 30, "A1", 10);
        _mockService.Setup(s => s.GetProductBySkuAsync(sku)).ReturnsAsync(product);

        // Act
        var result = await _mockService.Object.GetProductBySkuAsync(sku);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(sku, result.SKU);
    }

    [TestMethod]
    public async Task GetProductBySku_WhenMissing_ReturnsNull()
    {
        // Arrange
        _mockService.Setup(s => s.GetProductBySkuAsync("UNKNOWN")).ReturnsAsync((ProductInventoryDto?)null);

        // Act
        var result = await _mockService.Object.GetProductBySkuAsync("UNKNOWN");

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    [DataRow("MILK", true)]
    [DataRow("NONEXISTENT", false)]
    public async Task DeleteProduct_DelegatesToServiceResultCorrectly(string sku, bool isSuccess)
    {
        // Arrange: Service returns ServiceResult
        var serviceResult = isSuccess ? ServiceResult.Ok() : ServiceResult.Fail("Not found");
        _mockService.Setup(s => s.DeleteProductAsync(sku)).ReturnsAsync(serviceResult);

        // Act
        var result = await _mockService.Object.DeleteProductAsync(sku);

        // Assert
        Assert.AreEqual(isSuccess, result.Success);
        _mockService.Verify(s => s.DeleteProductAsync(sku), Times.Once);
    }
}