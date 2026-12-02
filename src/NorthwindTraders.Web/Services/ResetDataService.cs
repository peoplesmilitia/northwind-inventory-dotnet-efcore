using BYSResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NorthwindTraders.Web.Data;

namespace NorthwindTraders.Web.Services;

/// <summary>
/// PRE-BUILT — do not edit. Not graded: you write nothing here.
///
/// ResetAsync deletes every row, children first, and inserts the seed data again, inside ONE
/// transaction: if anything fails, nothing changes. It also clears SQLite's ID counters
/// (the sqlite_sequence table), so the next order is #16 again, the next shipment #3 and the
/// next payment #7. It refuses outside Development, so it can never run on real data.
/// </summary>
public class ResetDataService(NorthwindContext context, IWebHostEnvironment environment) : IResetDataService
{
    private readonly NorthwindContext _context = context;
    private readonly IWebHostEnvironment _environment = environment;

    public bool IsAllowed => _environment.IsDevelopment();

    public async Task<Result<bool>> ResetAsync()
    {
        var result = new Result<bool>();
        if (!IsAllowed)
        {
            result.AddError(new Error("ResetNotAllowed", "Reset data only runs in Development."));
            return result;
        }

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await _context.Database.BeginTransactionAsync();
            // Children before parents, so no foreign key is ever left pointing at a deleted row.
            await _context.Payments.ExecuteDeleteAsync();
            await _context.ShipmentLines.ExecuteDeleteAsync();
            await _context.Shipments.ExecuteDeleteAsync();
            await _context.OrderDetails.ExecuteDeleteAsync();
            await _context.Orders.ExecuteDeleteAsync();
            await _context.Products.ExecuteDeleteAsync();
            await _context.Customers.ExecuteDeleteAsync();
            await _context.Suppliers.ExecuteDeleteAsync();
            await _context.Categories.ExecuteDeleteAsync();

            // SQLite keeps the highest ID ever issued per table in sqlite_sequence. Clearing it
            // means the explicit seed IDs below become the highest again (orders: 15).
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM sqlite_sequence");

            _context.ChangeTracker.Clear();
            _context.Categories.AddRange(SeedData.Categories());
            _context.Suppliers.AddRange(SeedData.Suppliers());
            _context.Products.AddRange(SeedData.Products());
            _context.Customers.AddRange(SeedData.Customers());
            _context.Orders.AddRange(SeedData.Orders());
            _context.OrderDetails.AddRange(SeedData.OrderDetails());
            _context.Shipments.AddRange(SeedData.Shipments());
            _context.ShipmentLines.AddRange(SeedData.ShipmentLines());
            _context.Payments.AddRange(SeedData.Payments());
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            _context.ChangeTracker.Clear();
            return result.WithValue(true);
        }
        catch (Exception)
        {
            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            // The user sees a plain message; the Days 26-35 pattern with ex.Message also passes
            result.AddError(new Error("ResetFailed", "The data could not be reset. Nothing was changed."));
            return result;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // Rolls back without throwing: a failed rollback must not replace the error the catch returns.
    // Disposing the transaction in finally still ends it.
    private static async Task RollbackSafelyAsync(IDbContextTransaction? transaction)
    {
        if (transaction is null) return;
        try
        {
            await transaction.RollbackAsync();
        }
        catch (Exception)
        {
            // Keep the caller's error: its catch returns that next
        }
    }
}
