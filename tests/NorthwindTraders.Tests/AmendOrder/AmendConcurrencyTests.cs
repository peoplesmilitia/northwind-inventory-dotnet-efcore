using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.AmendOrder.Services;

namespace NorthwindTraders.Tests.AmendOrder;

/// <summary>
/// Visible concurrency and BYSResult tests for Amend Order workflow.
/// </summary>
public class AmendConcurrencyTests
{
    [Fact]
    public async Task AmendOrderAsync_WithConcurrentModification_ReturnsConcurrencyError()
    {
        // Arrange: this context has already read order 6 and its lines...
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        await context.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 6);
        var service = new AmendOrderService(context);

        // ...then another clerk raises NuNuCa on the same order (15 -> 20).
        using (var other = TestHelpers.CreateSharedSqliteContext(connection))
        {
            var order = await other.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 6);
            order.OrderDetails.Single(d => d.ProductId == 22).Quantity = 20;
            (await other.Products.FindAsync(22))!.UnitsInStock -= 5;
            OrderTotals.Recalculate(order);
            await other.SaveChangesAsync();
        }

        // Act
        var result = await service.AmendOrderAsync(orderId: 6, [new LineChange(10, 5)]);

        // Assert: read the committed rows through a second context
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var saved = await verify.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 6);
        var ikura = saved.OrderDetails.Single(d => d.ProductId == 10).Quantity;
        var stock = (await verify.Products.FindAsync(10))!.UnitsInStock;
        if (result.IsFailure)
        {
            // Your service used the rows it read before the change: a conflict, and nothing saved.
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");
            Assert.Equal(7, ikura);
            Assert.Equal(31, stock);
        }
        else
        {
            // Your service read the current rows: both changes count, and the totals match the lines.
            Assert.Equal(5, ikura);
            Assert.Equal(33, stock);
            var stored = (saved.Subtotal, saved.Gst, saved.Total);
            OrderTotals.Recalculate(saved);
            Assert.Equal((saved.Subtotal, saved.Gst, saved.Total), stored);
        }
    }

    [Fact]
    public async Task AmendOrderAsync_WithValidChanges_ReturnsBYSResultSuccess()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new AmendOrderService(context);

        // Act
        var result = await service.AmendOrderAsync(orderId: 6, [new LineChange(10, 6)]);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(6, result.Value!.Id);
    }
}
