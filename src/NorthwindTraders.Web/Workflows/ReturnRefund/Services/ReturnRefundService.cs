using BYSResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ReturnRefund.Services;

public class ReturnRefundService(NorthwindContext context) : IReturnRefundService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// TODO: Implement return/refund.
    ///
    /// Requirements: see "The contract" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> ProcessReturnAsync(int orderId, IReadOnlyList<ReturnLine> lines)
    {
        var result = new Result<Order>();
        // TODO: Implement the return/refund transaction
        // No lines check
        if (lines.Count == 0)
            return result.AddError(new Error("EmptyReturn", "Add at least one product to return."));
        // Invalid quantity check,cannot be 0 or less
        foreach (var returnLine in lines)
        {
            if (returnLine.Quantity <= 0)
                return result.AddError(new Error("InvalidQuantity", $"Product {returnLine.ProductId}: quantity must be at least 1."));
        }
        // Duplicate line check
        var seenReturnProductIds = new HashSet<int>();
        foreach (var returnLine in lines)
        {
            if (!seenReturnProductIds.Add(returnLine.ProductId))
                return result.AddError(new Error("DuplicateProduct", $"Product {returnLine.ProductId}: appears more than once."));
        }
        // Empty order check
        var existingOrderSnapshot = await _context.Orders
            .AsNoTracking()
            .Include(existingOrder => existingOrder.OrderDetails)
            .FirstOrDefaultAsync(existingOrder => existingOrder.Id == orderId);

        if (existingOrderSnapshot is not null)
        {
            var existingActiveLinesSnapshot = existingOrderSnapshot.OrderDetails.Where(existingLine => !existingLine.IsRemoved).ToList();

            if (existingActiveLinesSnapshot.Count > 0)
            {
                bool wouldEmpty = existingActiveLinesSnapshot.All(existingLine =>
                                        lines.Any(returnLine => returnLine.ProductId == existingLine.ProductId
                                                   && returnLine.Quantity >= existingLine.Quantity
                                            ));
                if (wouldEmpty)
                {
                    return result.AddError(new Error("EmptyOrder", $"This return would remove every line from order {orderId}. At least one line must stay on the order."));
                }
            }

        }
        // Begin transaction

        IDbContextTransaction? transaction = null;

        try
        {
            transaction = await _context.Database.BeginTransactionAsync();

            var existingOrder = await _context.Orders
                .Include(order => order.OrderDetails)
                .FirstOrDefaultAsync(order => order.Id == orderId);


            if (existingOrder is null)
            {
                return result.AddError(new Error("OrderNotFound", $"Order {orderId} does not exist"));
            }

            var existingActiveLines = existingOrder.OrderDetails.Where(existingLine => !existingLine.IsRemoved).ToList() ?? [];

            foreach (var returnLine in lines)
            {
                var existingOrderLine = existingActiveLines.FirstOrDefault(existingLine => existingLine.ProductId == returnLine.ProductId);

                if (existingOrderLine == null)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ProductNotOnOrder", $"Item with Id {returnLine.ProductId} not on this order"));
                }

                if (returnLine.Quantity > existingOrderLine.Quantity)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ReturnExceedsOrdered", $"Cannot return more quantity for item with id {returnLine.ProductId} than ordered."));
                }

                var returnedProduct = await _context.Products.FindAsync(returnLine.ProductId);

                if (returnedProduct == null)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ProductNotOnOrder", $"Item with Id {returnLine.ProductId} not on this order"));
                }

                existingOrderLine.Quantity -= returnLine.Quantity;

                if (existingOrderLine.Quantity == 0)
                    existingOrderLine.IsRemoved = true;

                returnedProduct.UnitsInStock += returnLine.Quantity;

            }
            OrderTotals.Recalculate(existingOrder);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return result.WithValue(existingOrder);

        }
        catch (DbUpdateConcurrencyException ex)
        {
            // The single entry that lost the race
            var entry = ex.Entries.First();

            PropertyValues? propertyValues = null;
            List<string> change = [];

            // Reading the current values below, only adds detail to the message.
            try
            {
                propertyValues = await entry.GetDatabaseValuesAsync();
                foreach (var column in propertyValues!.Properties)
                {
                    if (column.Name == "RowVersion") continue;
                    var before = entry.OriginalValues[column];
                    var now = propertyValues[column];
                    if (!Equals(before, now)) change.Add(column.Name);
                }
            }
            // If it fails, still report ConcurrencyConflict, just without the changed columns.
            catch (Exception)
            {

            }

            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            string message = string.Join(", ", change);
            return result.AddError(new Error("ConcurrencyConflict",
                $"Order {orderId} was changed by another user. {(string.IsNullOrEmpty(message) ? "" : $"Change: ({message}). ")}Nothing was saved. Reload and try again."));

        }
        catch (Exception)
        {
            await RollbackSafelyAsync(transaction);

            _context.ChangeTracker.Clear();

            return result.AddError(new Error("Internal", $"Return failed."));
        }

        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    /// <summary>
    /// TODO: Implement the data page read.
    ///
    /// Requirements: see "The data page" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> GetReturnDataAsync(int orderId)
    {
        var result = new Result<Order>();
        // TODO: Read the rows from the database
        Order? order = await _context.Orders
                .AsNoTracking()
                .Include(existingOrder => existingOrder.OrderDetails
                        .Where(orderLines => !orderLines.IsRemoved)
                        .OrderBy(orderDetail => orderDetail.ProductId))
                .ThenInclude(orderLine => orderLine.Product)
                .FirstOrDefaultAsync(existingOrder => existingOrder.Id == orderId);
        if (order == null)
            return result.AddError(new Error("OrderNotFound", $"Order {orderId} does not exist"));
        return result.WithValue(order);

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
