namespace NorthwindTraders.Web.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? ShippedDate { get; set; }
    public decimal Freight { get; set; }
    public string Status { get; set; } = "Pending";

    // Money, stored on the order. Every workflow that changes an order's lines calls
    // OrderTotals.Recalculate(order) in the same transaction, so these always match the lines.
    public decimal Subtotal { get; set; }
    public decimal Gst { get; set; }
    public decimal Total { get; set; }

    /// <summary>What the customer has paid against this order: the sum of its Payments (Pay Order raises it).</summary>
    public decimal AmountPaid { get; set; }

    /// <summary>What is still owed. Below zero means the store owes the customer a credit.
    /// Worked out from the stored values, not stored itself.</summary>
    public decimal Balance => Total - AmountPaid;

    /// <summary>
    /// Concurrency token for optimistic locking.
    /// EF Core checks this value on UPDATE -- if it has changed since the entity
    /// was read, a DbUpdateConcurrencyException is thrown.
    /// </summary>
    public Guid RowVersion { get; set; } = Guid.NewGuid();

    public Customer Customer { get; set; } = null!;
    public List<OrderDetail> OrderDetails { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
}
