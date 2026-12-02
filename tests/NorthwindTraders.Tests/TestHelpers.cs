using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Data;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Tests;

/// <summary>
/// Provides factory methods for creating test database contexts.
/// Use CreateTestDbContext() for fast unit tests (BYSResult logic, simple queries).
/// Use CreateSqliteTestDbContext() for transaction and concurrency tests.
/// </summary>
public static class TestHelpers
{
    /// <summary>
    /// Creates an InMemory DbContext for fast unit tests.
    /// Note: InMemory does NOT support transactions (BeginTransactionAsync does nothing).
    /// It does raise DbUpdateConcurrencyException, but run concurrency tests on SQLite.
    /// Does NOT call EnsureCreated (InMemory cannot seed RowVersion data).
    /// Use seed helper methods to add test data.
    /// </summary>
    public static NorthwindContext CreateTestDbContext(string? dbName = null)
    {
        dbName ??= Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseInMemoryDatabase(dbName)
            // InMemory has no transaction support. Ignore (rather than throw on) the
            // TransactionIgnoredWarning so a service that opens an explicit transaction
            // still runs here as a silent no-op — exactly as the Lab 3 instructions
            // promise. Transaction/concurrency behavior is covered by the SQLite factory.
            .ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        var context = new NorthwindContext(options);
        return context;
    }

    /// <summary>
    /// Creates a SQLite in-memory DbContext for transaction and concurrency tests.
    /// The connection must stay open for the database to persist.
    /// Dispose the connection after the test completes.
    /// </summary>
    public static (NorthwindContext Context, SqliteConnection Connection) CreateSqliteTestDbContext()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseSqlite(connection)
            .Options;
        var context = new NorthwindContext(options);
        context.Database.EnsureCreated();
        return (context, connection);
    }

    /// <summary>
    /// Creates an additional NorthwindContext sharing the same SQLite connection.
    /// Used for concurrency tests where two contexts need to see the same database.
    /// </summary>
    public static NorthwindContext CreateSharedSqliteContext(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseSqlite(connection)
            .Options;
        return new NorthwindContext(options);
    }

    // ----------------------------------------------------------------
    // Seed Helpers
    // ----------------------------------------------------------------

    public static Product SeedProduct(NorthwindContext context,
        int id = 1, string name = "Test Product", decimal price = 10.00m,
        int stock = 100, int categoryId = 1, int supplierId = 1)
    {
        SeedCategoryIfMissing(context, categoryId);
        SeedSupplierIfMissing(context, supplierId);

        var existing = context.Products.Find(id);
        if (existing is not null)
        {
            // Update to requested test values (upsert for SQLite with seed data)
            existing.Name = name;
            existing.UnitPrice = price;
            existing.UnitsInStock = stock;
            existing.UnitsOnOrder = 0;
            existing.ReorderLevel = 10;
            existing.CategoryId = categoryId;
            existing.SupplierId = supplierId;
            context.SaveChanges();
            return existing;
        }

        var product = new Product
        {
            Id = id,
            Name = name,
            UnitPrice = price,
            UnitsInStock = stock,
            UnitsOnOrder = 0,
            ReorderLevel = 10,
            CategoryId = categoryId,
            SupplierId = supplierId
        };
        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }

    public static Customer SeedCustomer(NorthwindContext context,
        int id = 1, string name = "Test Customer")
    {
        var existing = context.Customers.Find(id);
        if (existing is not null) return existing;

        var customer = new Customer
        {
            Id = id,
            CompanyName = name,
            ContactName = "Test Contact",
            City = "Test City",
            Country = "Test Country"
        };
        context.Customers.Add(customer);
        context.SaveChanges();
        return customer;
    }

    public static Order SeedOrderWithDetails(NorthwindContext context,
        int orderId = 1, int customerId = 1, int productId = 1, int quantity = 5)
    {
        SeedCustomerIfMissing(context, customerId);
        SeedProductIfMissing(context, productId);

        var order = context.Orders.Find(orderId);
        if (order is not null)
        {
            // Update to requested test values (upsert for SQLite with seed data)
            order.CustomerId = customerId;
            order.OrderDate = DateTime.UtcNow;
            order.Status = "Shipped";
            order.Freight = 10.00m;
            context.SaveChanges();
        }
        else
        {
            order = new Order
            {
                Id = orderId,
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                Status = "Shipped",
                Freight = 10.00m
            };
            context.Orders.Add(order);
            context.SaveChanges();
        }

        // Upsert order detail
        var detail = context.OrderDetails.Find(orderId, productId);
        if (detail is not null)
        {
            detail.UnitPrice = 10.00m;
            detail.Quantity = quantity;
            detail.Discount = 0;
            context.SaveChanges();
        }
        else
        {
            detail = new OrderDetail
            {
                OrderId = orderId,
                ProductId = productId,
                UnitPrice = 10.00m,
                Quantity = quantity,
                Discount = 0
            };
            context.OrderDetails.Add(detail);
            context.SaveChanges();
        }

        return order;
    }

    // ----------------------------------------------------------------
    // Private helpers to avoid duplicate key exceptions
    // ----------------------------------------------------------------

    private static void SeedCategoryIfMissing(NorthwindContext context, int id)
    {
        if (context.Categories.Find(id) is not null) return;
        context.Categories.Add(new Category
        {
            Id = id,
            Name = $"Test Category {id}",
            Description = "Test category for unit tests"
        });
        context.SaveChanges();
    }

    private static void SeedSupplierIfMissing(NorthwindContext context, int id)
    {
        if (context.Suppliers.Find(id) is not null) return;
        context.Suppliers.Add(new Supplier
        {
            Id = id,
            CompanyName = $"Test Supplier {id}",
            ContactName = "Test Contact",
            City = "Test City",
            Country = "Test Country"
        });
        context.SaveChanges();
    }

    private static void SeedCustomerIfMissing(NorthwindContext context, int id)
    {
        if (context.Customers.Find(id) is not null) return;
        context.Customers.Add(new Customer
        {
            Id = id,
            CompanyName = $"Test Customer {id}",
            ContactName = "Test Contact",
            City = "Test City",
            Country = "Test Country"
        });
        context.SaveChanges();
    }

    private static void SeedProductIfMissing(NorthwindContext context, int id)
    {
        if (context.Products.Find(id) is not null) return;
        SeedCategoryIfMissing(context, 1);
        SeedSupplierIfMissing(context, 1);
        context.Products.Add(new Product
        {
            Id = id,
            Name = $"Test Product {id}",
            UnitPrice = 10.00m,
            UnitsInStock = 100,
            UnitsOnOrder = 0,
            ReorderLevel = 10,
            CategoryId = 1,
            SupplierId = 1
        });
        context.SaveChanges();
    }
}
