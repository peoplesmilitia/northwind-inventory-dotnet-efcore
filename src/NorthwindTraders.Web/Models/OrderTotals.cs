namespace NorthwindTraders.Web.Models;

/// <summary>
/// PRE-BUILT — do not edit. Works out an order's Subtotal, GST (5%) and Total from its lines.
///
/// Every workflow that changes an order's lines calls Recalculate(order) after the change and
/// before SaveChangesAsync, in the same transaction, so the stored money always matches the lines.
/// The order's OrderDetails must be loaded. A removed line (IsRemoved) is not counted.
///
/// Rounding is to the cent, half away from zero (0.005 rounds up), which is how a till rounds.
/// The default Math.Round rounds half to even and would make some GST amounts a cent lower.
/// </summary>
public static class OrderTotals
{
    public const decimal GstRate = 0.05m;

    public static void Recalculate(Order order)
    {
        order.Subtotal = SubtotalOf(order.OrderDetails.Where(d => !d.IsRemoved).Select(d => (d.UnitPrice, d.Quantity, d.Discount)));
        order.Gst = Round(order.Subtotal * GstRate);
        order.Total = order.Subtotal + order.Gst;
    }

    public static decimal SubtotalOf(IEnumerable<(decimal UnitPrice, int Quantity, decimal Discount)> lines) =>
        Round(lines.Sum(l => l.UnitPrice * l.Quantity * (1 - l.Discount)));

    public static decimal Round(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
