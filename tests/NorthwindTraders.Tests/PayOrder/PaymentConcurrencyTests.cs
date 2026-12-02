using NorthwindTraders.Web.Workflows.PayOrder.Services;

namespace NorthwindTraders.Tests.PayOrder;

/// <summary>
/// Visible concurrency and BYSResult tests for Pay Order workflow.
/// </summary>
public class PaymentConcurrencyTests
{
    [Fact]
    public async Task PayOrderAsync_WithConcurrentModification_ReturnsConcurrencyError()
    {
        // Arrange: this clerk has already read order 7...
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        await context.Orders.FindAsync(7);
        var service = new PayOrderService(context);

        // ...then another clerk records a payment on the same order.
        using (var other = TestHelpers.CreateSharedSqliteContext(connection))
        {
            var order = await other.Orders.FindAsync(7);
            order!.AmountPaid = 200.00m;
            await other.SaveChangesAsync();
        }

        // Act: 150 fits the balance this clerk read (290.85) but not the real one (90.85),
        // so every success is wrong.
        var result = await service.PayOrderAsync(orderId: 7, amount: 150.00m);

        // Assert: read the committed row through a second context
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.True(result.IsFailure, "The payment saved over another clerk's payment on the same order");
        // ConcurrencyConflict if your service used the balance it read before the change,
        // Overpayment if it read the current balance.
        Assert.Contains(result.Errors, e => e.Code is "ConcurrencyConflict" or "Overpayment");
        Assert.Equal(200.00m, (await verify.Orders.FindAsync(7))!.AmountPaid);
    }

    [Fact]
    public async Task PayOrderAsync_WithValidAmount_ReturnsBYSResultSuccess()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new PayOrderService(context);

        // Act
        var result = await service.PayOrderAsync(orderId: 7, amount: 50.00m);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(50.00m, result.Value!.Amount);
    }
}
