using BYSResults;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Workflows.ProductRestock.Services;

// Interface extracted for DI best practices — inject IRestockService, not RestockService
public interface IRestockService
{
    Task<List<Product>> GetActiveProductsAsync();
    Task<Result<Product>> RestockProductAsync(int productId, int quantity);
}
