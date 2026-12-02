using NorthwindTraders.Web.Workflows.Checkout.Services;

namespace NorthwindTraders.Tests.Checkout;

/// <summary>
/// Visible concurrency and BYSResult tests for Checkout workflow.
/// Tests 3-4: Concurrency conflict detection and BYSResult correctness.
/// </summary>
public class CheckoutConcurrencyTests
{
    [Fact]
    public async Task ProcessCheckoutAsync_WithConcurrentModification_ReturnsConcurrencyError()
    {
        // Arrange: simulate concurrent modification
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, stock: 50);
        TestHelpers.SeedCustomer(context, id: 1);

        // Load product in another context to simulate concurrent user
        using var otherContext = TestHelpers.CreateSharedSqliteContext(connection);
        var otherProduct = await otherContext.Products.FindAsync(1);
        otherProduct!.UnitsInStock = 5; // Concurrent modification
        await otherContext.SaveChangesAsync();

        // Act: original context tries checkout with stale RowVersion
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 3) };
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert: read the committed rows through a second context
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var stock = (await verify.Products.FindAsync(1))!.UnitsInStock;
        if (result.IsFailure)
        {
            // Your service used the row it read before the change: a conflict, and nothing saved.
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");
            Assert.Equal(5, stock);
        }
        else
        {
            // Your service read the current stock: 5 - 3, never 50 - 3.
            Assert.Equal(2, stock);
        }
    }

    [Fact]
    public async Task ProcessCheckoutAsync_WithValidCart_ReturnsBYSResultSuccess()
    {
        // Arrange
        using var context = TestHelpers.CreateTestDbContext();
        TestHelpers.SeedProduct(context, id: 1, stock: 50);
        TestHelpers.SeedCustomer(context, id: 1);
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 2) };

        // Act
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }
}
