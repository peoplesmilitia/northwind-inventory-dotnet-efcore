using NorthwindTraders.Web.Workflows.PayOrder.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace NorthwindTraders.StudentTests
{
    public class PayOrderTests
    {
        // Based on PayOrderAsync_WithValidAmount_SavesPaymentAndAmountPaid() visible test
        [Fact]
        public async Task PayOrderAsync_WithAmountBelowBalance_CommitsPaymentAndAmountPaid()
        {
            // Arrange
            var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
            using var _ = connection;
            var service = new PayOrderService(context);

            // Act
            var result = await service.PayOrderAsync(orderId: 7, amount: 100.00m);

            // Assert
            Assert.True(result.IsSuccess);
            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            var order = await verify.Orders.Include(o => o.Payments).SingleAsync(o => o.Id == 7);
            Assert.Equal(100.00m, order.AmountPaid);
            Assert.Single(order.Payments);
        }

        // Based on PayOrderAsync_WithNonexistentOrder_RollsBackAndReturnsFailure visible test
        [Fact]
        public async Task PayOrderAsync_WithOverpayment_SavesNothing()
        {
            // Arrange
            var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
            using var _ = connection;
            var service = new PayOrderService(context);

            // Act
            var result = await service.PayOrderAsync(orderId: 7, amount: 1000.00m);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, e => e.Code == "Overpayment");
            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            var order = await verify.Orders.Include(o => o.Payments).SingleAsync(o => o.Id == 7);
            Assert.Equal(0.00m, order.AmountPaid);
            Assert.Empty(order.Payments);
        }

        // Based on PayOrderAsync_WithConcurrentModification_ReturnsConcurrencyError visible test
        [Fact]
        public async Task PayOrderAsync_WhenOrderChangedElsewhere_ReturnsConcurrencyConflict()
        {
            // Arrange
            var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
            using var _ = connection;
            await context.Orders.FindAsync(7);
            var service = new PayOrderService(context);

            // 2nd order 
            using (var other = TestHelpers.CreateSharedSqliteContext(connection))
            {
                var order = await other.Orders.FindAsync(7);
                order!.AmountPaid = 100.00m;
                await other.SaveChangesAsync();
            }

            // Act
            var result = await service.PayOrderAsync(orderId: 7, amount: 10.00m);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");
            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            Assert.Equal(100.00m, (await verify.Orders.FindAsync(7))!.AmountPaid);
            Assert.False(result.IsSuccess);
        }
    }
}
