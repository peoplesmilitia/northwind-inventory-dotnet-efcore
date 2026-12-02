using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.AmendOrder.Services;

namespace NorthwindTraders.Tests.AmendOrder;

/// <summary>
/// Visible transaction tests for Amend Order workflow. Seed data: order 6 (Pending) holds
/// 7 x Ikura (#10, $31.00, stock 31) and 15 x NuNuCa (#22, $14.00, stock 76). Chai (#1) is $18.00, stock 39.
/// </summary>
public class AmendTransactionTests
{
    [Fact]
    public async Task AmendOrderAsync_WithValidChanges_UpdatesLinesStockAndTotals()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new AmendOrderService(context);

        // Act: Ikura 7 -> 5, add 3 Chai, remove NuNuCa
        var result = await service.AmendOrderAsync(orderId: 6,
            [new LineChange(10, 5), new LineChange(1, 3), new LineChange(22, 0)]);

        // Assert
        Assert.True(result.IsSuccess, string.Join(", ", result.Errors.Select(e => e.Message)));
        // Read back through a SECOND context: the service's own context still holds the
        // change whether or not it committed (see ReturnTransactionTests).
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(33, (await verify.Products.FindAsync(10))!.UnitsInStock); // 31 + 2 back
        Assert.Equal(36, (await verify.Products.FindAsync(1))!.UnitsInStock);  // 39 - 3
        Assert.Equal(91, (await verify.Products.FindAsync(22))!.UnitsInStock); // 76 + 15 back
        var order = await verify.Orders.Include(o => o.OrderDetails).SingleAsync(o => o.Id == 6);
        Assert.Equal(2, order.OrderDetails.Count(d => !d.IsRemoved));
        // Soft delete: the NuNuCa row is still in the database, flagged as removed.
        Assert.True(order.OrderDetails.Single(d => d.ProductId == 22).IsRemoved);
        Assert.Equal(209.00m, order.Subtotal); // 5 x 31.00 + 3 x 18.00
        Assert.Equal(219.45m, order.Total);    // + GST 10.45
    }

    [Fact]
    public async Task AmendOrderAsync_WithNonexistentOrder_RollsBackAndReturnsFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new AmendOrderService(context);

        // Act
        var result = await service.AmendOrderAsync(orderId: 999, [new LineChange(1, 1)]);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "OrderNotFound"
            || e.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
            || e.Message.Contains("does not exist", StringComparison.OrdinalIgnoreCase));
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(39, (await verify.Products.FindAsync(1))!.UnitsInStock); // unchanged
    }
}
