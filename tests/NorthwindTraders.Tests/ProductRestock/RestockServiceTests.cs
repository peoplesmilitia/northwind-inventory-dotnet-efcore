using NorthwindTraders.Web.Workflows.ProductRestock.Services;

namespace NorthwindTraders.Tests.ProductRestock;

/// <summary>
/// Reference test examples -- demonstrates all four test categories:
/// 1. Transaction commit (success path)
/// 2. Transaction rollback (failure path)
/// 3. BYSResult correctness
///
/// Students should follow this pattern for their workflow tests.
/// </summary>
public class RestockServiceTests
{
    [Fact]
    public async Task RestockProductAsync_WithValidQuantity_IncrementsStockAndCommits()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, stock: 10);
        var service = new RestockService(context);

        // Act
        var result = await service.RestockProductAsync(productId: 1, quantity: 25);

        // Assert
        Assert.True(result.IsSuccess);
        var product = await context.Products.FindAsync(1);
        Assert.Equal(35, product!.UnitsInStock);
    }

    [Fact]
    public async Task RestockProductAsync_WithInvalidProductId_ReturnsFailureWithoutChanges()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new RestockService(context);

        // Act
        var result = await service.RestockProductAsync(productId: 999, quantity: 10);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "ProductNotFound");
    }

    [Fact]
    public async Task RestockProductAsync_WithZeroQuantity_ReturnsBYSResultFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, stock: 10);
        var service = new RestockService(context);

        // Act
        var result = await service.RestockProductAsync(productId: 1, quantity: 0);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "InvalidQuantity");
    }

    [Fact]
    public async Task RestockProductAsync_WithValidRestock_DecrementsUnitsOnOrder()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var product = TestHelpers.SeedProduct(context, id: 1, stock: 10);
        product.UnitsOnOrder = 20;
        await context.SaveChangesAsync();
        var service = new RestockService(context);

        // Act
        var result = await service.RestockProductAsync(productId: 1, quantity: 15);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value!.UnitsOnOrder); // 20 - 15 = 5
    }
}
