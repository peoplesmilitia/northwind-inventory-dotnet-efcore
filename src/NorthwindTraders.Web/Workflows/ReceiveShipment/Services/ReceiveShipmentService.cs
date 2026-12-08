using BYSResults;
using Microsoft.EntityFrameworkCore;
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
        // TODO: Implement the receive shipment transaction

        if (items == null || items.Count == 0)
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
            if (supplier == null)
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
                if (product == null)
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
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackSafelyAsync(transaction);

            var conflictMessage = "A product in this shipment was modified by another user. Reload and try again.";

            try
            {
                var entry = ex.Entries.FirstOrDefault();
                if (entry != null)
                {
                    var dbValues = await entry.GetDatabaseValuesAsync();
                    if (dbValues == null)
                    {
                        conflictMessage = "A product in this shipment was deleted by another user. Reload and try again.";
                    }
                    else
                    {
                        var conflictedProduct = entry.Entity as Product;
                        if (conflictedProduct != null)
                        {
                            var currentStock = dbValues.GetValue<int>("UnitsInStock");
                            conflictMessage = $"Product '{conflictedProduct.Name}' (ID {conflictedProduct.Id}) changed while saving (current stock is now {currentStock}). Reload and try again.";
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            _context.ChangeTracker.Clear();
            result.AddError(new Error("ConcurrencyConflict", conflictMessage));
            return result;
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
            if (transaction != null)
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

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            result.AddError(new Error("ProductNotFound", $"No product exists with ID {productId}."));
            return result;
        }

        var lines = await _context.ShipmentLines
            .AsNoTracking()
            .Include(l => l.Shipment)
                .ThenInclude(s => s!.Supplier)
            .Where(l => l.ProductId == productId)
            .OrderBy(l => l.ShipmentId)
            .ToListAsync();

        return result.WithValue(new ShipmentRows(product, lines));
    }

    private static async Task RollbackSafelyAsync(IDbContextTransaction? transaction)
    {
        if (transaction == null)
        {
            return;
        }

        try
        {
            await transaction.RollbackAsync();
        }
        catch (Exception)
        {
        }
    }
}