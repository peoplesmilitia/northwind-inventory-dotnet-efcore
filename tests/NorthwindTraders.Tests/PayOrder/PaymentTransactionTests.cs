using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.PayOrder.Services;

namespace NorthwindTraders.Tests.PayOrder;

/// <summary>
/// Visible transaction tests for Pay Order workflow. Seed data: order 7 (Bolido Comidas) totals
/// $290.85 and is unpaid.
/// </summary>
public class PaymentTransactionTests
{
    [Fact]
    public async Task PayOrderAsync_WithValidAmount_SavesPaymentAndAmountPaid()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new PayOrderService(context);

        // Act
        var result = await service.PayOrderAsync(orderId: 7, amount: 100.00m);

        // Assert
        Assert.True(result.IsSuccess, string.Join(", ", result.Errors.Select(e => e.Message)));
        // Read back through a SECOND context: the service's own context still holds the
        // change whether or not it committed (see ReturnRefund tests).
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var order = await verify.Orders.Include(o => o.Payments).SingleAsync(o => o.Id == 7);
        Assert.Equal(100.00m, order.AmountPaid);
        Assert.Equal(190.85m, order.Balance);
        Assert.Single(order.Payments);
    }

    [Fact]
    public async Task PayOrderAsync_WithNonexistentOrder_RollsBackAndReturnsFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new PayOrderService(context);

        // Act
        var result = await service.PayOrderAsync(orderId: 999, amount: 10.00m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "OrderNotFound"
            || e.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
            || e.Message.Contains("does not exist", StringComparison.OrdinalIgnoreCase));
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(6, await verify.Payments.CountAsync()); // only the seed's six
    }
}
