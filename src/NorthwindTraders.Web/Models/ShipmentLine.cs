namespace NorthwindTraders.Web.Models;

/// <summary>One product on a shipment. Key: ShipmentId + ProductId (like OrderDetail).</summary>
public class ShipmentLine
{
    public int ShipmentId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public Shipment Shipment { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
