using BYSResults;
using Microsoft.EntityFrameworkCore.Storage;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.PayOrder.Services;

public class PayOrderService(NorthwindContext context) : IPayOrderService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// TODO: Implement pay order.
    ///
    /// Requirements: see "The contract" on your workflow page.
    /// </summary>
    public async Task<Result<Payment>> PayOrderAsync(int orderId, decimal amount)
    {
        var result = new Result<Payment>();
        // TODO: Implement the pay order transaction
        result.AddError(new Error("NotImplemented", "Pay order not yet implemented."));
        return result;
    }

    /// <summary>
    /// TODO: Implement the data page read.
    ///
    /// Requirements: see "The data page" on your workflow page.
    /// </summary>
    public async Task<Result<Order>> GetPaymentDataAsync(int orderId)
    {
        var result = new Result<Order>();
        // TODO: Read the rows from the database
        result.AddError(new Error("NotImplemented", "Pay order data page not yet implemented."));
        return result;
    }

    private static async Task RollbackSafelyAsync(IDbContextTransaction? transaction)
    {
        if (transaction is null) return;
        try
        {
            await transaction.RollbackAsync();
        }
        catch (Exception)
        {
        }
    }
}
