using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Data;

namespace NorthwindTraders.Web.Services;

/// <summary>
/// Retrieves aggregate dashboard statistics via the service layer pattern.
/// Injected into the Home page instead of raw DbContext.
/// </summary>
public class DashboardService(NorthwindContext context) : IDashboardService
{
    private readonly NorthwindContext _context = context;

    public async Task<DashboardCounts> GetDashboardCountsAsync()
    {
        var products = await _context.Products.CountAsync();
        var categories = await _context.Categories.CountAsync();
        var customers = await _context.Customers.CountAsync();
        var orders = await _context.Orders.CountAsync();
        var suppliers = await _context.Suppliers.CountAsync();

        return new DashboardCounts(products, categories, customers, orders, suppliers);
    }
}
