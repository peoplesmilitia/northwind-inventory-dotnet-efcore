namespace NorthwindTraders.Web.Models;

/// <summary>Money paid against one order. An order can have several payments.</summary>
public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }

    public Order Order { get; set; } = null!;
}
