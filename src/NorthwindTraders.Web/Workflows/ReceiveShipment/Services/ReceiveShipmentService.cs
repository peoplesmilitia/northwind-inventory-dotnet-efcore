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
            result.AddError(new Error("EmptyShipment", "A shipment requires at least one line item."));
            return result;
        }

        if (items.Any(x => x.Quantity <= 0))
        {
            result.AddError(new Error("InvalidQuantity", "Received quantity must be greater than zero for all items."));
            return result;
        }

        if (items.Any(x => x.UnitCost <= 0))
        {
            result.AddError(new Error("InvalidCost", "Unit cost must be greater than zero for all items."));
            return result;
        }

        var trackedIds = new HashSet<int>();
        if (items.Any(x => !trackedIds.Add(x.ProductId)))
        {
            result.AddError(new Error("DuplicateProduct", "Each product may only appear once per shipment."));
            return result;
        }

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await _context.Database.BeginTransactionAsync();

            var supplier = await _context.Suppliers.FindAsync(supplierId);
            if (supplier is null)
            {
                result.AddError(new Error("SupplierNotFound", $"No supplier exists with ID {supplierId}."));
                return result;
            }

            var shipment = new Shipment
            {
                SupplierId = supplierId,
                ReceivedDate = DateTime.UtcNow
            };

            foreach (var lineItem in items)
            {
                var product = await _context.Products.FindAsync(lineItem.ProductId);
                if (product is null)
                {
                    _context.ChangeTracker.Clear();
                    result.AddError(new Error("ProductNotFound", $"No product exists with ID {lineItem.ProductId}."));
                    return result;
                }

                if (product.SupplierId != supplierId)
                {
                    _context.ChangeTracker.Clear();
                    result.AddError(new Error(
                        "WrongSupplier",
                        $"Product '{product.Name}' (ID {product.Id}) is supplied by supplier {product.SupplierId}, not supplier {supplierId} ({supplier.CompanyName})."));
                    return result;
                }

                product.UnitsInStock += lineItem.Quantity;

                shipment.Lines.Add(new ShipmentLine
                {
                    ProductId = lineItem.ProductId,
                    Quantity = lineItem.Quantity,
                    UnitCost = lineItem.UnitCost
                });
            }

            _context.Shipments.Add(shipment);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _context.ChangeTracker.Clear();

            return result.WithValue(shipment);
        }
        catch (Exception)
        {
            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            result.AddError(new Error("ReceiveShipmentFailed", "Unable to complete the shipment transaction. No changes were saved."));
            return result;
        }
        finally
        {
            if (transaction is not null)
            {
                await transaction.DisposeAsync();
            }
        }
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