using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

namespace NorthwindTraders.StudentTests;

public class ReceiveShipmentTests
{
    [Fact]
    public async Task ReceiveShipmentAsync_WithValidShipment_SavesLinesAndRaisesStock()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReceiveShipmentService(context);

        var result = await service.ReceiveShipmentAsync(supplierId: 4,
            [new ShipmentItem(13, 15, 4.50m), new ShipmentItem(28, 10, 19.00m)]);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(39, (await verify.Products.FindAsync(13))!.UnitsInStock);
        Assert.Equal(21, (await verify.Products.FindAsync(28))!.UnitsInStock);

        var shipment = await verify.Shipments
            .Include(s => s.Lines)
            .SingleAsync(s => s.Id == result.Value!.Id);
        Assert.Equal(4, shipment.SupplierId);
        Assert.Equal(2, shipment.Lines.Count);
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WithWrongSupplier_SavesNothing()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReceiveShipmentService(context);

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var shipmentsBefore = await verify.Shipments.CountAsync();
        var linesBefore = await verify.ShipmentLines.CountAsync();

        var result = await service.ReceiveShipmentAsync(supplierId: 4,
            [new ShipmentItem(13, 10, 4.50m), new ShipmentItem(1, 5, 18.00m)]);

        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "WrongSupplier");

        Assert.Equal(24, (await verify.Products.AsNoTracking().FirstAsync(p => p.Id == 13)).UnitsInStock);
        Assert.Equal(shipmentsBefore, await verify.Shipments.CountAsync());
        Assert.Equal(linesBefore, await verify.ShipmentLines.CountAsync());
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WhenStockChangedElsewhere_ReturnsConcurrencyConflict()
    {
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        await context.Products.FindAsync(13);
        var service = new ReceiveShipmentService(context);

        using (var other = TestHelpers.CreateSharedSqliteContext(connection))
        {
            var konbu = await other.Products.FindAsync(13);
            konbu!.UnitsInStock -= 4;
            await other.SaveChangesAsync();
        }

        var result = await service.ReceiveShipmentAsync(supplierId: 4, [new ShipmentItem(13, 40, 4.50m)]);

        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");

        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(20, (await verify.Products.AsNoTracking().FirstAsync(p => p.Id == 13)).UnitsInStock);
    }
}