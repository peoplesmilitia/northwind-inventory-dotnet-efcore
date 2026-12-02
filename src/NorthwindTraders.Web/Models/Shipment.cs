namespace NorthwindTraders.Web.Models;

/// <summary>A delivery received from a supplier. Its lines say which products came in.</summary>
public class Shipment
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public DateTime ReceivedDate { get; set; }

    public Supplier Supplier { get; set; } = null!;
    public List<ShipmentLine> Lines { get; set; } = [];
}
