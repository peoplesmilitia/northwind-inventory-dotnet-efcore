using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.Checkout.Services;

// Interface extracted for DI best practices — inject ICheckoutService, not CheckoutService
public interface ICheckoutService
{
    // Reject before the transaction, saving nothing: EmptyCart, InvalidQuantity, DuplicateProduct, ProductDiscontinued.
    // The order line's price comes from Product.UnitPrice. CartItem.UnitPrice is display only.
    Task<Result<Order>> ProcessCheckoutAsync(int customerId, IReadOnlyList<CartItem> items);

    // Data page (/checkout/data): one product and the order lines that hold it, read fresh.
    Task<Result<CheckoutRows>> GetCheckoutDataAsync(int productId);
}

/// <summary>What the Checkout data page shows: one product, and its order lines in order-number order.</summary>
public record CheckoutRows(Product Product, IReadOnlyList<OrderDetail> Lines);
