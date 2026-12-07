using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.Checkout.Services;
using Xunit;

namespace NorthwindTraders.StudentTests;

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
}