using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ReceiveShipment.Services;

// Interface extracted for DI best practices — inject IReceiveShipmentService, not ReceiveShipmentService
public interface IReceiveShipmentService
{
    // Workflow (/receive-shipment): save a shipment, its lines and the stock increase in ONE transaction.
    // Reject before the transaction, saving nothing: EmptyShipment, InvalidQuantity, InvalidCost, DuplicateProduct.
    Task<Result<Shipment>> ReceiveShipmentAsync(int supplierId, IReadOnlyList<ShipmentItem> items);

    // Data page (/receive-shipment/data): one product and the shipment lines that hold it, read fresh.
    Task<Result<ShipmentRows>> GetShipmentDataAsync(int productId);
}

/// <summary>What the Receive Shipment data page shows: one product, and its shipment lines in shipment-number order.</summary>
public record ShipmentRows(Product Product, IReadOnlyList<ShipmentLine> Lines);
