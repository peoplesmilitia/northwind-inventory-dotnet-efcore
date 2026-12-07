using NorthwindTraders.Web.Workflows.ReturnRefund.Services;

namespace NorthwindTraders.StudentTests
{
    public class ReturnRefundTests
    {
        [Fact]
        public async Task ProcessReturnAsync_WithValidReturn_SavesLinesStockAndTotals()
        {
            // Arrange
            var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
            using var _ = connection;
            var service = new ReturnRefundService(context);

            var orderSnapshot = await context.Orders
                            .Include(order => order.OrderDetails)
                            .ThenInclude(orderDetail => orderDetail.Product)
                            .AsNoTracking()
                            .FirstOrDefaultAsync(order => order.Id == 10);

            // Act
            var result = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 3), new ReturnLine(27, 1)]);

            using var verify = TestHelpers.CreateSharedSqliteContext(connection);

            var orderAfterReturn = await verify.Orders
                            .Include(order => order.OrderDetails)
                            .ThenInclude(orderDetail => orderDetail.Product)
                            .AsNoTracking()
                            .FirstOrDefaultAsync(order => order.Id == 10);

            OrderDetail? line26 = orderAfterReturn?.OrderDetails?.FirstOrDefault(line => line.ProductId == 26);
            OrderDetail? line27 = orderAfterReturn?.OrderDetails?.FirstOrDefault(line => line.ProductId == 27);

            int? increaseInStockFor26 = line26?.Product.UnitsInStock - orderSnapshot?.OrderDetails.First(line => line.ProductId == 26).Product.UnitsInStock;
            int? increaseInStockFor27 = line27?.Product.UnitsInStock - orderSnapshot?.OrderDetails.First(line => line.ProductId == 27).Product.UnitsInStock;
            decimal? orderCurrentTotal = orderAfterReturn?.Total;
            // Assert

            Assert.True(result.IsSuccess);
            Assert.Equal(5, line26?.Quantity);
            Assert.Equal(2, line27?.Quantity);
            Assert.Equal(3, increaseInStockFor26);
            Assert.Equal(1, increaseInStockFor27);
            Assert.Equal(169.58m, orderCurrentTotal);
        }
    }
}
