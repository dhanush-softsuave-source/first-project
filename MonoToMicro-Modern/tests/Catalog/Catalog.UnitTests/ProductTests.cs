using MonoToMicro.Catalog.Domain.Entities;
using MonoToMicro.Catalog.Domain.Enums;
using Xunit;

namespace Catalog.UnitTests;

public class ProductTests
{
    [Fact]
    public void DeductStock_ShouldReduceInventory()
    {
        // Arrange
        var product = new Product { Id = 1, Title = "Headlight", Inventory = 10, Status = ProductStatus.Active };

        // Act
        product.DeductStock(3);

        // Assert
        Assert.Equal(7, product.Inventory);
        Assert.Equal(ProductStatus.Active, product.Status);
    }

    [Fact]
    public void DeductStock_WhenDepleted_ShouldSetStatusToOutOfStock()
    {
        // Arrange
        var product = new Product { Id = 1, Title = "Headlight", Inventory = 5, Status = ProductStatus.Active };

        // Act
        product.DeductStock(5);

        // Assert
        Assert.Equal(0, product.Inventory);
        Assert.Equal(ProductStatus.OutOfStock, product.Status);
    }
}
