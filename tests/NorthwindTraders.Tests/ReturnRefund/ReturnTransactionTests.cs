using NorthwindTraders.Web.Workflows.ReturnRefund.Services;

namespace NorthwindTraders.Tests.ReturnRefund;

/// <summary>
/// Visible transaction tests for Return/Refund workflow. They use the seed data: order 10 holds
/// 8 x Ravioli Angelo (#26, stock 36) and 3 x Mascarpone Fabioli (#27, stock 9).
/// </summary>
public class ReturnTransactionTests
{
    [Fact]
    public async Task ProcessReturnAsync_WithValidReturn_RestoresStockAndUpdatesOrder()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReturnRefundService(context);

        // Act: return 3 x #26 and 1 x #27 from order 10
        var result = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 3), new ReturnLine(27, 1)]);

        // Assert
        Assert.True(result.IsSuccess, string.Join(", ", result.Errors.Select(e => e.Message)));
        // Read back through a SECOND context on the same connection, never through
        // `context` — the service's own context still holds the change in its change
        // tracker whether or not the transaction was committed, so a same-context
        // readback passes an implementation that never calls CommitAsync. Measured
        // Session 806: with `context` here, dropping CommitAsync from all three write
        // services failed ZERO visible tests. Do not "simplify" this back.
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(39, (await verify.Products.FindAsync(26))!.UnitsInStock); // 36 + 3
        Assert.Equal(10, (await verify.Products.FindAsync(27))!.UnitsInStock); // 9 + 1
        var order = await verify.Orders.FindAsync(10);
        Assert.Equal(161.50m, order!.Subtotal); // 5 x 19.50 + 2 x 32.00
        Assert.Equal(169.58m, order.Total);     // + GST 8.08
    }

    [Fact]
    public async Task ProcessReturnAsync_WithNonExistentOrder_RollsBackAndReturnsFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReturnRefundService(context);

        // Act
        var result = await service.ProcessReturnAsync(orderId: 999, [new ReturnLine(26, 1)]);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "OrderNotFound"
            || e.Message.Contains("not found", StringComparison.OrdinalIgnoreCase));
    }
}
