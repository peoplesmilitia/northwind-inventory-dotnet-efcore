using BYSResults;
using Microsoft.EntityFrameworkCore;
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
        foreach (var item in lines)
        {
            if (item.Quantity <= 0)
                return result.AddError(new Error("InvalidQuantity", $"Product {item.ProductId}: quantity must be at least 1."));
        }
        // Duplicate line check
        var seenLine = new HashSet<int>();
        foreach (var line in lines)
        {
            if (!seenLine.Add(line.ProductId))
                return result.AddError(new Error("DuplicateProduct", $"Product {line.ProductId}: appears more than once."));
        }
        // Empty order check
        var order = await _context.Orders
            .Include(o => o.OrderDetails)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is not null)
        {
            var orderActiveLines = order.OrderDetails.Where(d => !d.IsRemoved).ToList();

            if (orderActiveLines.Count > 0)
            {
                bool wouldEmpty = orderActiveLines.All(orderLine =>
                                        lines.Any(l => l.ProductId == orderLine.ProductId
                                                   && l.Quantity >= orderLine.Quantity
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

            var orderWithLines = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == orderId);


            if (orderWithLines is null)
            {
                return result.AddError(new Error("OrderNotFound", $"Order {orderId} does not exist"));
            }

            var orderWithActiveLines = orderWithLines?.OrderDetails.Where(d => !d.IsRemoved).ToList() ?? [];

            foreach (var line in lines)
            {
                var matchingProductOnOrder = orderWithActiveLines.FirstOrDefault(a => a.ProductId == line.ProductId);

                if (matchingProductOnOrder == null)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ProductNotOnOrder", $"Item with Id {line.ProductId} not on this order"));
                }

                if (line.Quantity > matchingProductOnOrder.Quantity)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ReturnExceedsOrdered", $"Cannot return more quantity for item with id {line.ProductId} than ordered."));
                }

                var productToBeReturned = await _context.Products.FindAsync(line.ProductId);

                if (productToBeReturned == null)
                {
                    _context.ChangeTracker.Clear();
                    return result.AddError(new Error("ProductNotOnOrder", $"Item with Id {line.ProductId} not on this order"));
                }

                matchingProductOnOrder.Quantity -= line.Quantity;

                if (matchingProductOnOrder.Quantity == 0)
                    matchingProductOnOrder.IsRemoved = true;

                productToBeReturned.UnitsInStock += line.Quantity;


            }
        }
        catch (Exception ex)
        {

        }
        finally
        {

        }
        return result;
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
        result.AddError(new Error("NotImplemented", "Return/refund data page not yet implemented."));
        return result;
    }
}
