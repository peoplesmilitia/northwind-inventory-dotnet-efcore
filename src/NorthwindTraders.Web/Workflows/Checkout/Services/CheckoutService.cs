using BYSResults;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.Checkout.Services;

public class CheckoutService(NorthwindContext context) : ICheckoutService
{
	private readonly NorthwindContext _context = context;

	public async Task<Result<Order>> ProcessCheckoutAsync(
		int customerId, IReadOnlyList<CartItem> items)
	{
		var result = new Result<Order>();
		try
		{
			if (items.Count == 0)
			{
				result.AddError(new Error("EmptyCart", "The cart is empty, cannot checkout an empty cart"));
				return result;
			}

			if (items.Any(i => i.Quantity <= 0))
			{
				result.AddError(new Error("InvalidQuantity", "Quantity must be a positive number"));
				return result;
			}

			var productIds = items.Select(i => i.ProductId).ToList();
			if (productIds.Distinct().Count() != productIds.Count)
			{
				result.AddError(new Error("DuplicateProduct", "A product can only appear once in the cart."));
				return result;
			}

			result.AddError(new Error("NotImplemented", "Checkout not yet implemented."));
			return result;
		}
		catch (Exception ex)
		{
			result.AddError(new Error("CheckoutError", ex.Message));
			return result;
		}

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
