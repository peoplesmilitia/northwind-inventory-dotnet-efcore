using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.PayOrder.Services;

// Interface extracted for DI best practices — inject IPayOrderService, not PayOrderService
public interface IPayOrderService
{
    // Workflow (/pay-order): save a payment and the order's new AmountPaid in ONE transaction.
    // Reject before the transaction, saving nothing: InvalidAmount.
    Task<Result<Payment>> PayOrderAsync(int orderId, decimal amount);

    // Data page (/pay-order/data): one order's Total, Paid and Balance, and its payments.
    Task<Result<Order>> GetPaymentDataAsync(int orderId);
}
