using BYSResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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
        // Check if amount is valid
        if (amount <= 0 || Math.Round(amount, 2) != amount)
        {
            result.AddError(new Error("InvalidAmount",
                "The payment amount must be positive and have no more than 2 decimal places."));
            return result;
        }

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await _context.Database
                .BeginTransactionAsync();

            var order = await _context.Orders.FindAsync(orderId);

            // Order not found
            if (order is null)
            {
                result.AddError(new Error("OrderNotFound", $"Order with ID {orderId} not found."));
                return result;
            }

            // Check overpayment
            if (amount > order.Balance)
            {
                result.AddError(new Error("Overpayment",
                    $"The payment of {amount:C} is more than the balance owed of {order.Balance:C}."));
                return result;
            }

            // Create payment and add to order.Payments
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentDate = DateTime.Now,
                Amount = amount
            };
            order.Payments.Add(payment);

            // Add amount to order.AmountPaid
            order.AmountPaid += amount;

            // Save changes and commit
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return result.WithValue(payment);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();

            PropertyValues? databaseValues;

            try
            {
                databaseValues = await entry.GetDatabaseValuesAsync();
                if (databaseValues is not null)
                {
                    var dbOrder = (Order)databaseValues.ToObject();

                    await RollbackSafelyAsync(transaction);
                    _context.ChangeTracker.Clear();
                    result.AddError(new Error("ConcurrencyConflict",
                        $"Another user changed order #{orderId} at the same time. " +
                      $"It now shows paid {dbOrder.AmountPaid:C} and balance {dbOrder.Balance:C}."));
                    return result;
                }
            }
            catch (Exception)
            {

            }

            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            result.AddError(new Error("ConcurrencyConflict",
                "Another user modified this product. Please reload and try again."));
            return result;
        }
        catch (Exception)
        {
            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            result.AddError(new Error("PaymentFailed",
                "The payment could not be saved. Nothing was changed."));
            return result;
        }

        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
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
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
        {
            result.AddError(new Error("OrderNotFound", $"Order with ID {orderId} not found."));
            return result;
        }

        order.Payments = order.Payments.OrderBy(p => p.Id).ToList();

        return result.WithValue(order);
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
