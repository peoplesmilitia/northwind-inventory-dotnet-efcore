using BYSResults;
using Microsoft.EntityFrameworkCore;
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
        if (lines.Count == 0)
            return result.AddError(new Error("EmptyReturn", "Add at least one product to return."));

        foreach (var item in lines)
        {
            if (item.Quantity <= 0)
                return result.AddError(new Error("InvalidQuantity", $"Product {item.ProductId}: quantity must be at least 1."));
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
