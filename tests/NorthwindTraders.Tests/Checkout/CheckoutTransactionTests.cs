using NorthwindTraders.Web.Workflows.Checkout.Services;

namespace NorthwindTraders.Tests.Checkout;

/// <summary>
/// Visible transaction tests for Checkout workflow.
/// Tests 1-2: Transaction commit (success) and rollback (failure).
/// </summary>
public class CheckoutTransactionTests
{
    [Fact]
    public async Task ProcessCheckoutAsync_WithValidCart_CreatesOrderAndDecrementsStock()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, name: "Widget", price: 10m, stock: 50);
        TestHelpers.SeedCustomer(context, id: 1);
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 3) };

        // Act
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsSuccess);
        // Read back through a SECOND context on the same connection, never through
        // `context` — the service's own context still holds the change in its change
        // tracker whether or not the transaction was committed, so a same-context
        // readback passes an implementation that never calls CommitAsync. Measured
        // Session 806: with `context` here, dropping CommitAsync from all three write
        // services failed ZERO visible tests. Do not "simplify" this back.
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var product = await verify.Products.FindAsync(1);
        Assert.Equal(47, product!.UnitsInStock); // 50 - 3
        // A new order was created for this checkout. (The SQLite test database is
        // created via EnsureCreated(), which seeds the reference Northwind orders, so
        // assert that THIS checkout's order exists — not that it is the only order.)
        Assert.NotNull(result.Value);
        var savedOrder = await verify.Orders.FindAsync(result.Value!.Id);
        Assert.NotNull(savedOrder);
        Assert.Equal(1, savedOrder!.CustomerId);
    }

    [Fact]
    public async Task ProcessCheckoutAsync_WithInsufficientStock_RollsBackAndReturnsFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, name: "Widget", price: 10m, stock: 2);
        TestHelpers.SeedCustomer(context, id: 1);
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 99) }; // More than available

        // Act
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "InsufficientStock"
            || e.Message.Contains("insufficient", StringComparison.OrdinalIgnoreCase));
        var product = await context.Products.FindAsync(1);
        Assert.Equal(2, product!.UnitsInStock); // Stock unchanged -- rolled back
    }
}
