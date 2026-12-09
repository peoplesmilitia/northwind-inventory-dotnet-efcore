using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

namespace NorthwindTraders.StudentTests;

public class ReceiveShipmentTests
{
    [Fact]
    public async Task ReceiveShipmentAsync_WithValidShipment_SavesLinesAndRaisesStock()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using (connection)
        using (context)
        {
            var service = new ReceiveShipmentService(context);

            var result = await service.ReceiveShipmentAsync(1, [new ShipmentItem(1, 11, 18.00m)]);

            Assert.True(result.IsSuccess);

            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            var chai = await verify.Products.FindAsync(1);
            Assert.Equal(50, chai!.UnitsInStock);

            var shipment = await verify.Shipments
                .Include(s => s.Lines)
                .FirstOrDefaultAsync(s => s.Id == result.Value!.Id);
            Assert.NotNull(shipment);
            Assert.Single(shipment!.Lines);
        }
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WithWrongSupplier_SavesNothing()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using (connection)
        using (context)
        {
            var service = new ReceiveShipmentService(context);

            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            var shipmentsBefore = await verify.Shipments.CountAsync();
            var shipmentLinesBefore = await verify.ShipmentLines.CountAsync();

            var result = await service.ReceiveShipmentAsync(1,
                [new ShipmentItem(1, 5, 18.00m), new ShipmentItem(4, 6, 22.00m)]);

            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, e => e.Code == "WrongSupplier");

            var chai = await verify.Products.FindAsync(1);
            Assert.Equal(39, chai!.UnitsInStock);
            Assert.Equal(shipmentsBefore, await verify.Shipments.CountAsync());
            Assert.Equal(shipmentLinesBefore, await verify.ShipmentLines.CountAsync());
        }
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WhenStockChangedElsewhere_ReturnsConcurrencyConflict()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using (connection)
        using (context)
        {
            await context.Products.FindAsync(2);
            var service = new ReceiveShipmentService(context);

            using (var other = TestHelpers.CreateSharedSqliteContext(connection))
            {
                var otherChang = await other.Products.FindAsync(2);
                otherChang!.UnitsInStock = 12;
                await other.SaveChangesAsync();
            }

            var result = await service.ReceiveShipmentAsync(1, [new ShipmentItem(2, 10, 19.00m)]);

            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");

            using var verify = TestHelpers.CreateSharedSqliteContext(connection);
            var chang = await verify.Products.FindAsync(2);
            Assert.Equal(12, chang!.UnitsInStock);
        }
    }
}