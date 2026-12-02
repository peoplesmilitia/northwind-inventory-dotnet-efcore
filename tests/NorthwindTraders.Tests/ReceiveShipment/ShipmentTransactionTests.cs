using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

namespace NorthwindTraders.Tests.ReceiveShipment;

/// <summary>
/// Visible transaction tests for Receive Shipment workflow. Seed data: Tokyo Traders (supplier 4)
/// supplies Konbu (#13, stock 24) and Gravad lax (#28, stock 11). Chai (#1) is supplier 1's.
/// </summary>
public class ShipmentTransactionTests
{
    [Fact]
    public async Task ReceiveShipmentAsync_WithValidShipment_SavesShipmentLinesAndStock()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReceiveShipmentService(context);

        // Act
        var result = await service.ReceiveShipmentAsync(supplierId: 4,
            [new ShipmentItem(13, 40, 4.50m), new ShipmentItem(28, 20, 19.00m)]);

        // Assert
        Assert.True(result.IsSuccess, string.Join(", ", result.Errors.Select(e => e.Message)));
        // Read back through a SECOND context: the service's own context still holds the
        // change whether or not it committed (see ReturnTransactionTests).
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(64, (await verify.Products.FindAsync(13))!.UnitsInStock); // 24 + 40
        Assert.Equal(31, (await verify.Products.FindAsync(28))!.UnitsInStock); // 11 + 20
        var shipment = await verify.Shipments.Include(s => s.Lines).SingleAsync(s => s.Id == result.Value!.Id);
        Assert.Equal(2, shipment.Lines.Count);
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WithNonexistentProduct_RollsBackAndReturnsFailure()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReceiveShipmentService(context);

        // Act: the first line is fine, the second names a product that does not exist
        var result = await service.ReceiveShipmentAsync(supplierId: 4,
            [new ShipmentItem(13, 40, 4.50m), new ShipmentItem(999, 5, 1.00m)]);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "ProductNotFound"
            || e.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)
            || e.Message.Contains("does not exist", StringComparison.OrdinalIgnoreCase));
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        Assert.Equal(24, (await verify.Products.FindAsync(13))!.UnitsInStock); // unchanged
        Assert.Equal(2, await verify.Shipments.CountAsync());                  // only the seed's two
    }
}
