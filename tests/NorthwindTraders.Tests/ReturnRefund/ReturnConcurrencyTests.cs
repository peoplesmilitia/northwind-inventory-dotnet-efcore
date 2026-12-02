using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.ReturnRefund.Services;

namespace NorthwindTraders.Tests.ReturnRefund;

/// <summary>
/// Visible concurrency and BYSResult tests for Return/Refund workflow.
/// </summary>
public class ReturnConcurrencyTests
{
    [Fact]
    public async Task ProcessReturnAsync_WithConcurrentModification_ReturnsConcurrencyError()
    {
        // Arrange: this context has already read order 10 and its lines...
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        await context.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 10);
        var service = new ReturnRefundService(context);

        // ...then another user returns one of #27 on the same order (3 -> 2).
        using (var other = TestHelpers.CreateSharedSqliteContext(connection))
        {
            var order = await other.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 10);
            order.OrderDetails.Single(d => d.ProductId == 27).Quantity = 2;
            (await other.Products.FindAsync(27))!.UnitsInStock += 1;
            OrderTotals.Recalculate(order);
            await other.SaveChangesAsync();
        }

        // Act: the return saves new totals on an order this context read before the change
        var result = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 1)]);

        // Assert: read the committed rows through a second context
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var saved = await verify.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 10);
        var ravioli = saved.OrderDetails.Single(d => d.ProductId == 26).Quantity;
        var stock = (await verify.Products.FindAsync(26))!.UnitsInStock;
        if (result.IsFailure)
        {
            // Your service used the rows it read before the change: a conflict, and nothing saved.
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");
            Assert.Equal(8, ravioli);
            Assert.Equal(36, stock);
        }
        else
        {
            // Your service read the current rows: both returns count, and the totals match the lines.
            Assert.Equal(7, ravioli);
            Assert.Equal(37, stock);
            var stored = (saved.Subtotal, saved.Gst, saved.Total);
            OrderTotals.Recalculate(saved);
            Assert.Equal((saved.Subtotal, saved.Gst, saved.Total), stored);
        }
    }

    [Fact]
    public async Task ProcessReturnAsync_WithValidReturn_ReturnsBYSResultSuccess()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReturnRefundService(context);

        // Act
        var result = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(27, 1)]);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(10, result.Value!.Id);
    }
}
