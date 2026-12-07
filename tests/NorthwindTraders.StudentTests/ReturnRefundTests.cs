using NorthwindTraders.Web.Workflows.ReturnRefund.Services;

namespace NorthwindTraders.StudentTests
{
    public class ReturnRefundTests
    {
        /// <summary>
        /// With valid return ProcessRetrurnAsync update lines, stock of product and total of the remaining order.
        /// </summary>
        /// <returns></returns>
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

        [Fact]
        public async Task ProcessReturnAsync_WhenOneLineExceedsOrdered_SavesNothing()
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
            var result = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 1), new ReturnLine(27, 15)]);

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
            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, e => e.Code == "ReturnExceedsOrdered");
            Assert.Equal(8, line26?.Quantity);
            Assert.Equal(3, line27?.Quantity);
            Assert.Equal(0, increaseInStockFor26);
            Assert.Equal(0, increaseInStockFor27);
            Assert.Equal(264.6m, orderCurrentTotal);
        }

        [Fact]
        public async Task ProcessReturnAsync_WhenOrderChangedElsewhere_ReturnsConcurrencyConflict()
        {
            // Arrange
            var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
            using var _ = connection;
            var service = new ReturnRefundService(context);

            using var anotherContext = TestHelpers.CreateSharedSqliteContext(connection);
            var anotherService = new ReturnRefundService(anotherContext);

            // Act
            var resultOne = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 1), new ReturnLine(27, 1)]);
            var resultTwo = await anotherService.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 2), new ReturnLine(27, 1)]);
            var resultThree = await service.ProcessReturnAsync(orderId: 10, [new ReturnLine(26, 3), new ReturnLine(27, 1)]);

            // Assert
            // First two should pass for third the fail to simulte two users make a change to same order.
            Assert.True(resultOne.IsSuccess);
            Assert.True(resultTwo.IsSuccess);
            Assert.True(resultThree.IsFailure);
            Assert.Contains(resultThree.Errors, e => e.Code == "ConcurrencyConflict");
        }
    }
}
