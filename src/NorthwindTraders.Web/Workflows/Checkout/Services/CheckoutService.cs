using BYSResults;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.Checkout.Services;

public class CheckoutService(NorthwindContext context) : ICheckoutService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// TODO: Implement checkout.
    ///
    /// Requirements: see "The contract" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> ProcessCheckoutAsync(
        int customerId, IReadOnlyList<CartItem> items)
    {
        var result = new Result<Order>();
        // TODO: Implement checkout transaction
        result.AddError(new Error("NotImplemented", "Checkout not yet implemented."));
        return result;
    }

    /// <summary>
    /// TODO: Implement the data page read.
    ///
    /// Requirements: see "The data page" on your workflow page.
    /// </summary>
    public async Task<Result<CheckoutRows>> GetCheckoutDataAsync(int productId)
    {
        var result = new Result<CheckoutRows>();
        // TODO: Read the rows from the database
        result.AddError(new Error("NotImplemented", "Checkout data page not yet implemented."));
        return result;
    }
}
