using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.AmendOrder.Services;

// Interface extracted for DI best practices — inject IAmendOrderService, not AmendOrderService
public interface IAmendOrderService
{
    // Workflow (/amend-order): change a pending order's lines, stock and totals in ONE transaction.
    // Reject before the transaction, saving nothing: NoChanges, InvalidQuantity, DuplicateProduct, EmptyOrder, ProductDiscontinued.
    Task<Result<Order>> AmendOrderAsync(int orderId, IReadOnlyList<LineChange> changes);

    // Data page (/amend-order/data): one order, its lines with price and stock, and its totals.
    Task<Result<Order>> GetAmendDataAsync(int orderId);
}
