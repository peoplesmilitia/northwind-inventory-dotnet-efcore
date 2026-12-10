namespace NorthwindTraders.Web.Models;

/// <summary>One product received on a shipment, with what the store paid for each.</summary>
public record ShipmentItem(int ProductId, string ProductName, int Quantity, decimal UnitCost)
{
	public ShipmentItem(int ProductId, int Quantity, decimal UnitCost)
		: this(ProductId, "", Quantity, UnitCost) { }
}
