using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.Checkout.Services;
using Xunit;

namespace NorthwindTraders.StudentTests;

/// <summary>
/// My own tests for the Checkout workflow: one for commit, one for rollback, one for a concurrency conflict.
/// Each one reads the result back through a second context on the same connection,
/// because the service's own context still holds its changes whether or not they were committed.
/// </summary>
public class CheckoutWorkflowTests
{
    [Fact]
    public async Task ProcessCheckoutAsync_WithValidCart_SavesOrderAndLowersStock()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, name: "Widget", price: 10m, stock: 50);
        TestHelpers.SeedCustomer(context, id: 1);
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 2) };

        // Act
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);

        var product = await verify.Products.FindAsync(1);
        Assert.Equal(48, product!.UnitsInStock); // 50 - 2

        var savedOrder = await verify.Orders.FindAsync(result.Value!.Id);
        Assert.NotNull(savedOrder);
        Assert.Equal(1, savedOrder!.CustomerId);
        Assert.Equal(20m, savedOrder.Subtotal); // 2 x $10.00
        Assert.Equal(1m, savedOrder.Gst);       // 5% of $20.
        Assert.Equal(21m, savedOrder.Total);

        var lines = await verify.OrderDetails
            .Where(d => d.OrderId == savedOrder.Id)
            .ToListAsync();
        Assert.Single(lines);
        Assert.Equal(1, lines[0].ProductId);
        Assert.Equal(2, lines[0].Quantity);
        Assert.Equal(10m, lines[0].UnitPrice);
    }

    [Fact]
    public async Task ProcessCheckoutAsync_WithTooMuchQuantity_SavesNothing()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, name: "Widget", price: 10m, stock: 2);
        TestHelpers.SeedCustomer(context, id: 1);
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 99) }; // more than the 2 in stock

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var ordersBefore = await verify.Orders.CountAsync();
        var linesBefore = await verify.OrderDetails.CountAsync();

        // Act
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "InsufficientStock");

        var product = await verify.Products.AsNoTracking().FirstAsync(p => p.Id == 1);
        Assert.Equal(2, product.UnitsInStock); // stock unchanged
        Assert.Equal(ordersBefore, await verify.Orders.CountAsync());
        Assert.Equal(linesBefore, await verify.OrderDetails.CountAsync());
    }

    [Fact]
    public async Task ProcessCheckoutAsync_WhenStockChangedElsewhere_ReturnsConcurrencyConflict()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        TestHelpers.SeedProduct(context, id: 1, name: "Widget", price: 10m, stock: 50);
        TestHelpers.SeedCustomer(context, id: 1);

        // The service's context reads the product first, so it holds the old RowVersion
        await context.Products.FindAsync(1);

        // Another user changes the same product and saves first
        using var otherContext = TestHelpers.CreateSharedSqliteContext(connection);
        var otherProduct = await otherContext.Products.FindAsync(1);
        otherProduct!.UnitsInStock = 5;
        await otherContext.SaveChangesAsync();

        // Act: the service tries to save with the old RowVersion
        var service = new CheckoutService(context);
        var items = new List<CartItem> { new(1, "Widget", 10m, 3) };
        var result = await service.ProcessCheckoutAsync(customerId: 1, items);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var product = await verify.Products.AsNoTracking().FirstAsync(p => p.Id == 1);
        Assert.Equal(5, product.UnitsInStock);
    }
}