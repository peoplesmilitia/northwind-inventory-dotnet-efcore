using BYSResults;
using Microsoft.EntityFrameworkCore.Storage;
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

        if (items is null || items.Count == 0)
        {
            result.AddError(new Error("EmptyShipment", "A shipment must include at least one item."));
            return result;
        }

        if (items.Any(item => item.Quantity <= 0))
        {
            result.AddError(new Error("InvalidQuantity", "Every item quantity must be greater than zero."));
            return result;
        }

        if (items.Any(item => item.UnitCost <= 0))
        {
            result.AddError(new Error("InvalidCost", "Every item unit cost must be greater than zero."));
            return result;
        }

        var seenProductIds = new HashSet<int>();
        foreach (var item in items)
        {
            if (!seenProductIds.Add(item.ProductId))
            {
                result.AddError(new Error("DuplicateProduct", $"Product #{item.ProductId} appears more than once in this shipment."));
                return result;
            }
        }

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

    // Rolls back without throwing: a failed rollback must not replace the error the catch returns.
    // Disposing the transaction in finally still ends it.
    private static async Task RollbackSafelyAsync(IDbContextTransaction? transaction)
    {
        if (transaction is null) return;
        try
        {
            await transaction.RollbackAsync();
        }
        catch (Exception)
        {
            // Keep the caller's error: its catch returns that next
        }
    }
}