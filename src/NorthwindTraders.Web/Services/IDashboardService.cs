namespace NorthwindTraders.Web.Services;

/// <summary>
/// Provides aggregate statistics for the dashboard home page.
/// Keeps the Razor component free from direct DbContext dependency.
/// </summary>
public interface IDashboardService
{
    Task<DashboardCounts> GetDashboardCountsAsync();
}

/// <summary>
/// Simple record holding entity counts for the dashboard cards.
/// </summary>
public record DashboardCounts(
    int Products,
    int Categories,
    int Customers,
    int Orders,
    int Suppliers);
