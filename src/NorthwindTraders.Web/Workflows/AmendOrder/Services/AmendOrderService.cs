using BYSResults;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.AmendOrder.Services;

public class AmendOrderService(NorthwindContext context) : IAmendOrderService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// TODO: Implement amend order.
    ///
    /// Requirements: see "The contract" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> AmendOrderAsync(int orderId, IReadOnlyList<LineChange> changes)
    {
        var result = new Result<Order>();
        // TODO: Implement the amend order transaction
        result.AddError(new Error("NotImplemented", "Amend order not yet implemented."));
        return result;
    }

    /// <summary>
    /// TODO: Implement the data page read.
    ///
    /// Requirements: see "The data page" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> GetAmendDataAsync(int orderId)
    {
        var result = new Result<Order>();
        // TODO: Read the rows from the database
        result.AddError(new Error("NotImplemented", "Amend order data page not yet implemented."));
        return result;
    }
}
