namespace NorthwindTraders.Web.Models;

public class OrderDetail
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }

    // Soft delete: a removed line keeps its row with IsRemoved = true. It is no longer
    // on the order: totals, rules and pages skip it. Never delete the row.
    public bool IsRemoved { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
