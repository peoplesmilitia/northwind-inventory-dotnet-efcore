using BYSResults;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

public class ReceiveShipmentService(NorthwindContext context) : IReceiveShipmentService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// TODO: Implement receive shipment.
    ///
    /// Requirements: see "The contract" on your workflow page.
    /// </summary>
    public async Task<Result<Shipment>> ReceiveShipmentAsync(int supplierId, IReadOnlyList<ShipmentItem> items)
    {
        var result = new Result<Shipment>();
        // TODO: Implement the receive shipment transaction
        result.AddError(new Error("NotImplemented", "Receive shipment not yet implemented."));
        return result;
    }

    /// <summary>
    /// TODO: Implement the data page read.
    ///
    /// Requirements: see "The data page" on your workflow page.
    /// </summary>
    public async Task<Result<ShipmentRows>> GetShipmentDataAsync(int productId)
    {
        var result = new Result<ShipmentRows>();
        // TODO: Read the rows from the database
        result.AddError(new Error("NotImplemented", "Receive shipment data page not yet implemented."));
        return result;
    }
}
