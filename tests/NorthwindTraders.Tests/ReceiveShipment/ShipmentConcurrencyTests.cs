using NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

namespace NorthwindTraders.Tests.ReceiveShipment;

/// <summary>
/// Visible concurrency and BYSResult tests for Receive Shipment workflow.
/// </summary>
public class ShipmentConcurrencyTests
{
    [Fact]
    public async Task ReceiveShipmentAsync_WithConcurrentModification_ReturnsConcurrencyError()
    {
        // Arrange: this context has already read Konbu...
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        await context.Products.FindAsync(13);
        var service = new ReceiveShipmentService(context);

        // ...then another user sells some (a checkout lowers its stock).
        using (var other = TestHelpers.CreateSharedSqliteContext(connection))
        {
            var konbu = await other.Products.FindAsync(13);
            konbu!.UnitsInStock -= 4;
            await other.SaveChangesAsync();
        }

        // Act
        var result = await service.ReceiveShipmentAsync(supplierId: 4, [new ShipmentItem(13, 40, 4.50m)]);

        // Assert: read the committed row through a second context
        using var verify = TestHelpers.CreateSharedSqliteContext(connection);
        var stock = (await verify.Products.FindAsync(13))!.UnitsInStock;
        if (result.IsFailure)
        {
            // Your service used the row it read before the change: a conflict, and nothing saved.
            Assert.Contains(result.Errors, e => e.Code == "ConcurrencyConflict");
            Assert.Equal(20, stock);
        }
        else
        {
            // Your service read the current stock: 20 + 40, never 24 + 40.
            Assert.Equal(60, stock);
        }
    }

    [Fact]
    public async Task ReceiveShipmentAsync_WithValidShipment_ReturnsBYSResultSuccess()
    {
        // Arrange
        var (context, connection) = TestHelpers.CreateSqliteTestDbContext();
        using var _ = connection;
        var service = new ReceiveShipmentService(context);

        // Act
        var result = await service.ReceiveShipmentAsync(supplierId: 4, [new ShipmentItem(28, 20, 19.00m)]);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(4, result.Value!.SupplierId);
    }
}
