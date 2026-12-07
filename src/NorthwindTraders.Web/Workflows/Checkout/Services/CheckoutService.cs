using BYSResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
		IDbContextTransaction? transaction = null;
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

			var discontinuedProduct = await _context.Products
				.AsNoTracking()
				.FirstOrDefaultAsync(p => productIds.Contains(p.Id) && p.Discontinued);
			if (discontinuedProduct is not null)
			{
				result.AddError(new Error("ProductDiscontinued",
					$"{discontinuedProduct.Name} (#{discontinuedProduct.Id}) is discontinued and cannot be ordered"));
				return result;
			}

			transaction = await _context.Database.BeginTransactionAsync();

			var customer = await _context.Customers.FindAsync(customerId);
			if (customer is null)
			{
				result.AddError(new Error("CustomerNotFound", $"Customer with ID {customerId} not found"));
				return result;
			}

			var products = new List<Product>();
			foreach (var item in items)
			{
				var product = await _context.Products.FindAsync(item.ProductId);
				if (product is null)
				{
					result.AddError(new Error("ProductNotFound", $"Product with ID {item.ProductId} not found"));
					return result;
				}

				if (item.Quantity > product.UnitsInStock)
				{
					result.AddError(new Error("InsufficientStock",
						$"Not enough stock for {product.Name} (#{product.Id}). Requested: {item.Quantity}, Available: {product.UnitsInStock}"));
					return result;
				}
				products.Add(product);
			}

			var order = new Order
			{
				CustomerId = customerId,
				OrderDate = DateTime.UtcNow
			};

			for (var i = 0; i < items.Count; i++)
			{
				var item = items[i];
				var product = products[i];
				order.OrderDetails.Add(new OrderDetail
				{
					ProductId = product.Id,
					Quantity = item.Quantity,
					UnitPrice = product.UnitPrice
				});

				product.UnitsInStock -= item.Quantity;
			}


			_context.Orders.Add(order);
			OrderTotals.Recalculate(order);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return result.WithValue(order);

		}
		catch (DbUpdateConcurrencyException)
		{
			await RollbackSafelyAsync(transaction);
			_context.ChangeTracker.Clear();

			var message = "Another user changed a product in this order. Please reload and try again";
			try
			{
				var ids = items.Select(i => i.ProductId).ToList();
				var current = await _context.Products
					.AsNoTracking()
					.Where(p => ids.Contains(p.Id))
					.Select(p => new { p.Name, p.UnitsInStock })
					.ToListAsync();
				var stockText = string.Join(", ", current.Select(p => $"{p.Name}: {p.UnitsInStock} in stock"));
				message = $"Another user changed a product in this order. Now: {stockText}. Please reload and try again";
			}
			catch (Exception)
			{
			}

			result.AddError(new Error("ConcurrencyConflict", message));
			return result;
		}
		catch (Exception)
		{
			await RollbackSafelyAsync(transaction);
			_context.ChangeTracker.Clear();
			result.AddError(new Error("CheckoutFailed", "The order could not be saved. Nothing was changed"));
			return result;
		}
		finally
		{
			if (transaction is not null) await transaction.DisposeAsync();
		}
	}

	public async Task<Result<CheckoutRows>> GetCheckoutDataAsync(int productId)
	{
		var result = new Result<CheckoutRows>();

		try
		{
			var product = await _context.Products
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == productId);
			if (product is null)
			{
				result.AddError(new Error("ProductNotFound", $"Product with ID {productId} not found."));
				return result;
			}

			var lines = await _context.OrderDetails
				.AsNoTracking()
				.Include(d => d.Order)
					.ThenInclude(o => o.Customer)
				.Where(d => d.ProductId == productId && !d.IsRemoved)
				.OrderBy(d => d.OrderId)
				.ToListAsync();

			return result.WithValue(new CheckoutRows(product, lines));
		}
		catch (Exception)
		{
			result.AddError(new Error("DataLoadFailed", "The data could not be loaded. Please try again."));
			return result;
		}
	}

	private static async Task RollbackSafelyAsync(IDbContextTransaction? transaction)
	{
		if (transaction is null) return;
		try
		{
			await transaction.RollbackAsync();
		}
		catch (Exception)
		{
		}
	}
}
