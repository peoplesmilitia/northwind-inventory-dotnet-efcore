namespace NorthwindTraders.Web.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
    public int UnitsOnOrder { get; set; }
    public int ReorderLevel { get; set; }
    public bool Discontinued { get; set; }

    /// <summary>
    /// Concurrency token for optimistic locking.
    /// EF Core checks this value on UPDATE -- if it has changed since the entity
    /// was read, a DbUpdateConcurrencyException is thrown.
    /// </summary>
    public Guid RowVersion { get; set; } = Guid.NewGuid();

    public Category Category { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
}
