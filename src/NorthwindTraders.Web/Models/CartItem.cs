namespace NorthwindTraders.Web.Models;

// UnitPrice is for showing the cart. The order line's price comes from Product.UnitPrice.
public record CartItem(int ProductId, string ProductName, decimal UnitPrice, int Quantity);
