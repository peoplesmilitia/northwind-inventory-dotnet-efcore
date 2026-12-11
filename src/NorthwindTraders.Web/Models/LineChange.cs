namespace NorthwindTraders.Web.Models;

/// <summary>
/// One change to a pending order's lines. NewQuantity is the quantity the line should have
/// after the change: 0 removes the line, a product not yet on the order adds a line, any other
/// value changes the quantity.
/// </summary>
public record LineChange(int ProductId, string ProductName, int NewQuantity)
{
	public LineChange(int ProductId, int NewQuantity)
		: this(ProductId, "", NewQuantity) { }
}
