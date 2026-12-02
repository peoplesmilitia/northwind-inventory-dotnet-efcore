using BYSResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ProductRestock.Services;

/// <summary>
/// REFERENCE IMPLEMENTATION: Demonstrates the full OLTP transaction pattern.
/// Students should study this service and follow the same pattern in their workflow.
///
/// Key patterns demonstrated:
/// 1. Explicit transaction (BeginTransactionAsync)
/// 2. RowVersion concurrency handling (DbUpdateConcurrencyException)
/// 3. BYSResult pattern (Result&lt;T&gt;) for success/failure reporting
/// 4. Proper commit/rollback lifecycle
/// </summary>
public class RestockService(NorthwindContext context) : IRestockService
{
    private readonly NorthwindContext _context = context;

    /// <summary>
    /// Returns all active (non-discontinued) products, ordered by product ID.
    /// Used by the Restock page to populate the product dropdown.
    /// </summary>
    public async Task<List<Product>> GetActiveProductsAsync()
        => await _context.Products
            // The list is display-only, so this query tracks nothing and the stock shown is read fresh on every load
            .AsNoTracking()
            .Where(p => !p.Discontinued)
            .OrderBy(p => p.Id)
            .ToListAsync();

    /// <summary>
    /// Restocks a product by adding units to inventory.
    /// </summary>
    public async Task<Result<Product>> RestockProductAsync(int productId, int quantity)
    {
        var result = new Result<Product>();

        if (quantity <= 0)
        {
            result.AddError(new Error("InvalidQuantity", "Restock quantity must be greater than zero."));
            return result;
        }

        // Declared above try so the catch and finally blocks can see it
        IDbContextTransaction? transaction = null;
        try
        {
            // Start it inside try: a locked database throws here, and the catch handles it
            transaction = await _context.Database
                .BeginTransactionAsync();
            var product = await _context.Products.FindAsync(productId);
            if (product is null)
            {
                result.AddError(new Error("ProductNotFound", $"Product with ID {productId} not found."));
                return result;
            }

            product.UnitsInStock += quantity;
            product.UnitsOnOrder = Math.Max(0, product.UnitsOnOrder - quantity);

            await _context.SaveChangesAsync(); // RowVersion check happens here
            await transaction.CommitAsync();

            // Stop tracking the saved product, or the next FindAsync returns this cached copy and misses another user's change
            _context.Entry(product).State = EntityState.Detached;

            return result.WithValue(product);
        }
        catch (DbUpdateConcurrencyException)
        {
            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            result.AddError(new Error("ConcurrencyConflict",
                "Another user modified this product. Please reload and try again."));
            return result;
        }
        catch (Exception)
        {
            // Begin may have thrown, leaving transaction null
            await RollbackSafelyAsync(transaction);
            _context.ChangeTracker.Clear();
            // The user sees a plain message; the Days 26-35 pattern with ex.Message also passes
            result.AddError(new Error("RestockFailed", "The restock could not be saved. Nothing was changed."));
            return result;
        }
        // Always release the transaction; disposing one that never committed rolls it back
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
