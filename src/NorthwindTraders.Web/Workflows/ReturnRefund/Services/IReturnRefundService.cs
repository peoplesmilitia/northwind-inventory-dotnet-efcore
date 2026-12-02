using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ReturnRefund.Services;

// Interface extracted for DI best practices — inject IReturnRefundService, not ReturnRefundService
public interface IReturnRefundService
{
    // Workflow (/return-refund): return several lines of one order in ONE transaction.
    // Reject before the transaction, saving nothing: EmptyReturn, InvalidQuantity, DuplicateProduct, EmptyOrder.
    Task<Result<Order>> ProcessReturnAsync(int orderId, IReadOnlyList<ReturnLine> lines);

    // Data page (/return-refund/data): one order, its lines with their stock, and its totals.
    Task<Result<Order>> GetReturnDataAsync(int orderId);
}
