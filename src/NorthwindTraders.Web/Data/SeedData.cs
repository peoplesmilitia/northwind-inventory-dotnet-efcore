using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Data;

/// <summary>
/// PRE-BUILT — do not edit. The seed data, in one place. NorthwindContext seeds the database
/// from it (HasData), and ResetDataService puts it back from it, so both always agree.
/// Every method returns new objects on each call.
/// </summary>
public static class SeedData
{
    // Deterministic GUIDs for seed rows (derived from the row ID for reproducibility)
    private static Guid G(int id) => new($"00000000-0000-0000-0000-{id:D12}");

    public static List<Category> Categories() =>
    [
                new Category { Id = 1, Name = "Beverages", Description = "Soft drinks, coffees, teas, beers" },
                new Category { Id = 2, Name = "Condiments", Description = "Sweet and savory sauces, relishes, spreads" },
                new Category { Id = 3, Name = "Confections", Description = "Desserts, candies, and sweet breads" },
                new Category { Id = 4, Name = "Dairy Products", Description = "Cheeses and milk-based products" },
                new Category { Id = 5, Name = "Grains/Cereals", Description = "Breads, crackers, pasta, and cereal" },
                new Category { Id = 6, Name = "Meat/Poultry", Description = "Prepared meats and poultry" },
                new Category { Id = 7, Name = "Produce", Description = "Dried fruit and bean curd" },
                new Category { Id = 8, Name = "Seafood", Description = "Seaweed and fish" }
    ];

    public static List<Supplier> Suppliers() =>
    [
                new Supplier { Id = 1, CompanyName = "Exotic Liquids", ContactName = "Charlotte Cooper", City = "London", Country = "UK" },
                new Supplier { Id = 2, CompanyName = "New Orleans Cajun Delights", ContactName = "Shelley Burke", City = "New Orleans", Country = "USA" },
                new Supplier { Id = 3, CompanyName = "Grandma Kelly's Homestead", ContactName = "Regina Murphy", City = "Ann Arbor", Country = "USA" },
                new Supplier { Id = 4, CompanyName = "Tokyo Traders", ContactName = "Yoshi Nagase", City = "Tokyo", Country = "Japan" },
                new Supplier { Id = 5, CompanyName = "Cooperativa de Quesos", ContactName = "Antonio del Valle", City = "Oviedo", Country = "Spain" }
    ];

    public static List<Product> Products() =>
    [
                new Product { Id = 1, Name = "Chai", SupplierId = 1, CategoryId = 1, UnitPrice = 18.00m, UnitsInStock = 39, UnitsOnOrder = 0, ReorderLevel = 10, Discontinued = false, RowVersion = G(1) },
                new Product { Id = 2, Name = "Chang", SupplierId = 1, CategoryId = 1, UnitPrice = 19.00m, UnitsInStock = 17, UnitsOnOrder = 40, ReorderLevel = 25, Discontinued = false, RowVersion = G(2) },
                new Product { Id = 3, Name = "Aniseed Syrup", SupplierId = 1, CategoryId = 2, UnitPrice = 10.00m, UnitsInStock = 13, UnitsOnOrder = 70, ReorderLevel = 25, Discontinued = false, RowVersion = G(3) },
                new Product { Id = 4, Name = "Chef Anton's Cajun Seasoning", SupplierId = 2, CategoryId = 2, UnitPrice = 22.00m, UnitsInStock = 53, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(4) },
                new Product { Id = 5, Name = "Chef Anton's Gumbo Mix", SupplierId = 2, CategoryId = 2, UnitPrice = 21.35m, UnitsInStock = 0, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = true, RowVersion = G(5) },
                new Product { Id = 6, Name = "Grandma's Boysenberry Spread", SupplierId = 3, CategoryId = 2, UnitPrice = 25.00m, UnitsInStock = 120, UnitsOnOrder = 0, ReorderLevel = 25, Discontinued = false, RowVersion = G(6) },
                new Product { Id = 7, Name = "Uncle Bob's Organic Dried Pears", SupplierId = 3, CategoryId = 7, UnitPrice = 30.00m, UnitsInStock = 15, UnitsOnOrder = 0, ReorderLevel = 10, Discontinued = false, RowVersion = G(7) },
                new Product { Id = 8, Name = "Northwoods Cranberry Sauce", SupplierId = 3, CategoryId = 2, UnitPrice = 40.00m, UnitsInStock = 6, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(8) },
                new Product { Id = 9, Name = "Mishi Kobe Niku", SupplierId = 4, CategoryId = 6, UnitPrice = 97.00m, UnitsInStock = 29, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = true, RowVersion = G(9) },
                new Product { Id = 10, Name = "Ikura", SupplierId = 4, CategoryId = 8, UnitPrice = 31.00m, UnitsInStock = 31, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(10) },
                new Product { Id = 11, Name = "Queso Cabrales", SupplierId = 5, CategoryId = 4, UnitPrice = 21.00m, UnitsInStock = 22, UnitsOnOrder = 30, ReorderLevel = 30, Discontinued = false, RowVersion = G(11) },
                new Product { Id = 12, Name = "Queso Manchego La Pastora", SupplierId = 5, CategoryId = 4, UnitPrice = 38.00m, UnitsInStock = 86, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(12) },
                new Product { Id = 13, Name = "Konbu", SupplierId = 4, CategoryId = 8, UnitPrice = 6.00m, UnitsInStock = 24, UnitsOnOrder = 0, ReorderLevel = 5, Discontinued = false, RowVersion = G(13) },
                new Product { Id = 14, Name = "Tofu", SupplierId = 4, CategoryId = 7, UnitPrice = 23.25m, UnitsInStock = 35, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(14) },
                new Product { Id = 15, Name = "Genen Shouyu", SupplierId = 4, CategoryId = 2, UnitPrice = 15.50m, UnitsInStock = 39, UnitsOnOrder = 0, ReorderLevel = 5, Discontinued = false, RowVersion = G(15) },
                new Product { Id = 16, Name = "Pavlova", SupplierId = 3, CategoryId = 3, UnitPrice = 17.45m, UnitsInStock = 29, UnitsOnOrder = 0, ReorderLevel = 10, Discontinued = false, RowVersion = G(16) },
                new Product { Id = 17, Name = "Alice Mutton", SupplierId = 3, CategoryId = 6, UnitPrice = 39.00m, UnitsInStock = 0, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = true, RowVersion = G(17) },
                new Product { Id = 18, Name = "Carnarvon Tigers", SupplierId = 3, CategoryId = 8, UnitPrice = 62.50m, UnitsInStock = 42, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(18) },
                new Product { Id = 19, Name = "Teatime Chocolate Biscuits", SupplierId = 1, CategoryId = 3, UnitPrice = 9.20m, UnitsInStock = 25, UnitsOnOrder = 0, ReorderLevel = 5, Discontinued = false, RowVersion = G(19) },
                new Product { Id = 20, Name = "Sir Rodney's Marmalade", SupplierId = 1, CategoryId = 3, UnitPrice = 81.00m, UnitsInStock = 40, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(20) },
                new Product { Id = 21, Name = "Guarana Fantastica", SupplierId = 2, CategoryId = 1, UnitPrice = 4.50m, UnitsInStock = 20, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = true, RowVersion = G(21) },
                new Product { Id = 22, Name = "NuNuCa Nuss-Nougat-Creme", SupplierId = 5, CategoryId = 3, UnitPrice = 14.00m, UnitsInStock = 76, UnitsOnOrder = 0, ReorderLevel = 30, Discontinued = false, RowVersion = G(22) },
                new Product { Id = 23, Name = "Gumbar Gummibarchen", SupplierId = 5, CategoryId = 3, UnitPrice = 31.23m, UnitsInStock = 15, UnitsOnOrder = 0, ReorderLevel = 0, Discontinued = false, RowVersion = G(23) },
                new Product { Id = 24, Name = "Schoggi Schokolade", SupplierId = 5, CategoryId = 3, UnitPrice = 43.90m, UnitsInStock = 49, UnitsOnOrder = 0, ReorderLevel = 30, Discontinued = false, RowVersion = G(24) },
                new Product { Id = 25, Name = "Gnocchi di nonna Alice", SupplierId = 3, CategoryId = 5, UnitPrice = 38.00m, UnitsInStock = 21, UnitsOnOrder = 10, ReorderLevel = 30, Discontinued = false, RowVersion = G(25) },
                new Product { Id = 26, Name = "Ravioli Angelo", SupplierId = 3, CategoryId = 5, UnitPrice = 19.50m, UnitsInStock = 36, UnitsOnOrder = 0, ReorderLevel = 20, Discontinued = false, RowVersion = G(26) },
                new Product { Id = 27, Name = "Mascarpone Fabioli", SupplierId = 5, CategoryId = 4, UnitPrice = 32.00m, UnitsInStock = 9, UnitsOnOrder = 40, ReorderLevel = 25, Discontinued = false, RowVersion = G(27) },
                new Product { Id = 28, Name = "Gravad lax", SupplierId = 4, CategoryId = 8, UnitPrice = 26.00m, UnitsInStock = 11, UnitsOnOrder = 50, ReorderLevel = 25, Discontinued = false, RowVersion = G(28) },
                new Product { Id = 29, Name = "Cote de Blaye", SupplierId = 1, CategoryId = 1, UnitPrice = 263.50m, UnitsInStock = 17, UnitsOnOrder = 0, ReorderLevel = 15, Discontinued = false, RowVersion = G(29) },
                new Product { Id = 30, Name = "Chartreuse verte", SupplierId = 1, CategoryId = 1, UnitPrice = 18.00m, UnitsInStock = 69, UnitsOnOrder = 0, ReorderLevel = 5, Discontinued = false, RowVersion = G(30) }
    ];

    public static List<Customer> Customers() =>
    [
                new Customer { Id = 1, CompanyName = "Alfreds Futterkiste", ContactName = "Maria Anders", City = "Berlin", Country = "Germany" },
                new Customer { Id = 2, CompanyName = "Ana Trujillo Emparedados", ContactName = "Ana Trujillo", City = "Mexico City", Country = "Mexico" },
                new Customer { Id = 3, CompanyName = "Antonio Moreno Taqueria", ContactName = "Antonio Moreno", City = "Mexico City", Country = "Mexico" },
                new Customer { Id = 4, CompanyName = "Around the Horn", ContactName = "Thomas Hardy", City = "London", Country = "UK" },
                new Customer { Id = 5, CompanyName = "Berglunds snabbkop", ContactName = "Christina Berglund", City = "Lulea", Country = "Sweden" },
                new Customer { Id = 6, CompanyName = "Blauer See Delikatessen", ContactName = "Hanna Moos", City = "Mannheim", Country = "Germany" },
                new Customer { Id = 7, CompanyName = "Bolido Comidas", ContactName = "Martin Sommer", City = "Madrid", Country = "Spain" },
                new Customer { Id = 8, CompanyName = "Bottom-Dollar Markets", ContactName = "Elizabeth Lincoln", City = "Tsawwassen", Country = "Canada" },
                new Customer { Id = 9, CompanyName = "Centro comercial Moctezuma", ContactName = "Francisco Chang", City = "Mexico City", Country = "Mexico" },
                new Customer { Id = 10, CompanyName = "Chop-suey Chinese", ContactName = "Yang Wang", City = "Bern", Country = "Switzerland" }
    ];

    /// <summary>
    /// The 15 seed orders. Subtotal, GST and Total come from their lines (OrderTotals);
    /// AmountPaid is the sum of the order's seed payments.
    /// </summary>
    public static List<Order> Orders()
    {
        List<Order> orders =
        [
                    new Order { Id = 1, CustomerId = 1, OrderDate = new DateTime(2026, 1, 5), ShippedDate = (DateTime?)new DateTime(2026, 1, 8), Freight = 12.50m, Status = "Delivered", RowVersion = G(1) },
                    new Order { Id = 2, CustomerId = 2, OrderDate = new DateTime(2026, 1, 10), ShippedDate = (DateTime?)new DateTime(2026, 1, 13), Freight = 8.75m, Status = "Delivered", RowVersion = G(2) },
                    new Order { Id = 3, CustomerId = 3, OrderDate = new DateTime(2026, 1, 15), ShippedDate = (DateTime?)new DateTime(2026, 1, 18), Freight = 15.00m, Status = "Delivered", RowVersion = G(3) },
                    new Order { Id = 4, CustomerId = 4, OrderDate = new DateTime(2026, 1, 20), ShippedDate = (DateTime?)new DateTime(2026, 1, 22), Freight = 6.25m, Status = "Shipped", RowVersion = G(4) },
                    new Order { Id = 5, CustomerId = 5, OrderDate = new DateTime(2026, 1, 25), ShippedDate = (DateTime?)new DateTime(2026, 1, 28), Freight = 22.00m, Status = "Shipped", RowVersion = G(5) },
                    new Order { Id = 6, CustomerId = 6, OrderDate = new DateTime(2026, 2, 1), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(6) },
                    new Order { Id = 7, CustomerId = 7, OrderDate = new DateTime(2026, 2, 3), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(7) },
                    new Order { Id = 8, CustomerId = 8, OrderDate = new DateTime(2026, 2, 5), ShippedDate = (DateTime?)new DateTime(2026, 2, 8), Freight = 18.50m, Status = "Delivered", RowVersion = G(8) },
                    new Order { Id = 9, CustomerId = 1, OrderDate = new DateTime(2026, 2, 10), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(9) },
                    new Order { Id = 10, CustomerId = 3, OrderDate = new DateTime(2026, 2, 12), ShippedDate = (DateTime?)new DateTime(2026, 2, 15), Freight = 9.80m, Status = "Shipped", RowVersion = G(10) },
                    new Order { Id = 11, CustomerId = 5, OrderDate = new DateTime(2026, 2, 14), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(11) },
                    new Order { Id = 12, CustomerId = 9, OrderDate = new DateTime(2026, 2, 16), ShippedDate = (DateTime?)new DateTime(2026, 2, 19), Freight = 14.25m, Status = "Delivered", RowVersion = G(12) },
                    new Order { Id = 13, CustomerId = 10, OrderDate = new DateTime(2026, 2, 18), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(13) },
                    new Order { Id = 14, CustomerId = 4, OrderDate = new DateTime(2026, 2, 20), ShippedDate = (DateTime?)new DateTime(2026, 2, 23), Freight = 11.00m, Status = "Shipped", RowVersion = G(14) },
                    new Order { Id = 15, CustomerId = 2, OrderDate = new DateTime(2026, 2, 22), ShippedDate = (DateTime?)null, Freight = 0.00m, Status = "Pending", RowVersion = G(15) }
        ];
        var lines = OrderDetails();
        var paid = Payments();
        foreach (var order in orders)
        {
            order.Subtotal = OrderTotals.SubtotalOf(lines.Where(d => d.OrderId == order.Id)
                .Select(d => (d.UnitPrice, d.Quantity, d.Discount)));
            order.Gst = OrderTotals.Round(order.Subtotal * OrderTotals.GstRate);
            order.Total = order.Subtotal + order.Gst;
            order.AmountPaid = paid.Where(a => a.OrderId == order.Id).Sum(a => a.Amount);
        }
        return orders;
    }

    public static List<OrderDetail> OrderDetails() =>
    [
                // Order 1 (Delivered)
                new OrderDetail { OrderId = 1, ProductId = 1, UnitPrice = 18.00m, Quantity = 5, Discount = 0.0m },
                new OrderDetail { OrderId = 1, ProductId = 3, UnitPrice = 10.00m, Quantity = 10, Discount = 0.0m },
                new OrderDetail { OrderId = 1, ProductId = 19, UnitPrice = 9.20m, Quantity = 3, Discount = 0.0m },
                // Order 2 (Delivered)
                new OrderDetail { OrderId = 2, ProductId = 2, UnitPrice = 19.00m, Quantity = 8, Discount = 0.0m },
                new OrderDetail { OrderId = 2, ProductId = 6, UnitPrice = 25.00m, Quantity = 2, Discount = 0.05m },
                // Order 3 (Delivered)
                new OrderDetail { OrderId = 3, ProductId = 11, UnitPrice = 21.00m, Quantity = 4, Discount = 0.0m },
                new OrderDetail { OrderId = 3, ProductId = 14, UnitPrice = 23.25m, Quantity = 6, Discount = 0.0m },
                new OrderDetail { OrderId = 3, ProductId = 29, UnitPrice = 263.50m, Quantity = 1, Discount = 0.0m },
                // Order 4 (Shipped)
                new OrderDetail { OrderId = 4, ProductId = 4, UnitPrice = 22.00m, Quantity = 10, Discount = 0.10m },
                new OrderDetail { OrderId = 4, ProductId = 16, UnitPrice = 17.45m, Quantity = 5, Discount = 0.0m },
                // Order 5 (Shipped)
                new OrderDetail { OrderId = 5, ProductId = 7, UnitPrice = 30.00m, Quantity = 3, Discount = 0.0m },
                new OrderDetail { OrderId = 5, ProductId = 25, UnitPrice = 38.00m, Quantity = 2, Discount = 0.0m },
                new OrderDetail { OrderId = 5, ProductId = 30, UnitPrice = 18.00m, Quantity = 12, Discount = 0.05m },
                // Order 6 (Pending)
                new OrderDetail { OrderId = 6, ProductId = 10, UnitPrice = 31.00m, Quantity = 7, Discount = 0.0m },
                new OrderDetail { OrderId = 6, ProductId = 22, UnitPrice = 14.00m, Quantity = 15, Discount = 0.0m },
                // Order 7 (Pending)
                new OrderDetail { OrderId = 7, ProductId = 12, UnitPrice = 38.00m, Quantity = 4, Discount = 0.0m },
                new OrderDetail { OrderId = 7, ProductId = 18, UnitPrice = 62.50m, Quantity = 2, Discount = 0.0m },
                // Order 8 (Delivered)
                new OrderDetail { OrderId = 8, ProductId = 15, UnitPrice = 15.50m, Quantity = 20, Discount = 0.10m },
                new OrderDetail { OrderId = 8, ProductId = 20, UnitPrice = 81.00m, Quantity = 1, Discount = 0.0m },
                new OrderDetail { OrderId = 8, ProductId = 24, UnitPrice = 43.90m, Quantity = 3, Discount = 0.0m },
                // Order 9 (Pending)
                new OrderDetail { OrderId = 9, ProductId = 1, UnitPrice = 18.00m, Quantity = 12, Discount = 0.0m },
                new OrderDetail { OrderId = 9, ProductId = 8, UnitPrice = 40.00m, Quantity = 5, Discount = 0.0m },
                // Order 10 (Shipped)
                new OrderDetail { OrderId = 10, ProductId = 26, UnitPrice = 19.50m, Quantity = 8, Discount = 0.0m },
                new OrderDetail { OrderId = 10, ProductId = 27, UnitPrice = 32.00m, Quantity = 3, Discount = 0.0m },
                // Order 11 (Pending)
                new OrderDetail { OrderId = 11, ProductId = 13, UnitPrice = 6.00m, Quantity = 25, Discount = 0.0m },
                new OrderDetail { OrderId = 11, ProductId = 28, UnitPrice = 26.00m, Quantity = 4, Discount = 0.0m },
                // Order 12 (Delivered)
                new OrderDetail { OrderId = 12, ProductId = 23, UnitPrice = 31.23m, Quantity = 6, Discount = 0.0m },
                new OrderDetail { OrderId = 12, ProductId = 30, UnitPrice = 18.00m, Quantity = 10, Discount = 0.0m },
                // Order 13 (Pending)
                new OrderDetail { OrderId = 13, ProductId = 4, UnitPrice = 22.00m, Quantity = 3, Discount = 0.0m },
                new OrderDetail { OrderId = 13, ProductId = 11, UnitPrice = 21.00m, Quantity = 7, Discount = 0.0m },
                new OrderDetail { OrderId = 13, ProductId = 16, UnitPrice = 17.45m, Quantity = 10, Discount = 0.0m },
                // Order 14 (Shipped)
                new OrderDetail { OrderId = 14, ProductId = 6, UnitPrice = 25.00m, Quantity = 5, Discount = 0.0m },
                new OrderDetail { OrderId = 14, ProductId = 10, UnitPrice = 31.00m, Quantity = 3, Discount = 0.0m },
                // Order 15 (Pending)
                new OrderDetail { OrderId = 15, ProductId = 29, UnitPrice = 263.50m, Quantity = 2, Discount = 0.0m },
                new OrderDetail { OrderId = 15, ProductId = 7, UnitPrice = 30.00m, Quantity = 4, Discount = 0.0m },
                new OrderDetail { OrderId = 15, ProductId = 14, UnitPrice = 23.25m, Quantity = 8, Discount = 0.05m }
    ];

    /// <summary>Two earlier deliveries, so the shipments list is not empty. Next shipment: #3.</summary>
    public static List<Shipment> Shipments() =>
    [
        new Shipment { Id = 1, SupplierId = 3, ReceivedDate = new DateTime(2026, 1, 12) },
        new Shipment { Id = 2, SupplierId = 5, ReceivedDate = new DateTime(2026, 2, 2) }
    ];

    public static List<ShipmentLine> ShipmentLines() =>
    [
        new ShipmentLine { ShipmentId = 1, ProductId = 6, Quantity = 20, UnitCost = 18.00m },
        new ShipmentLine { ShipmentId = 1, ProductId = 7, Quantity = 10, UnitCost = 22.00m },
        new ShipmentLine { ShipmentId = 2, ProductId = 11, Quantity = 30, UnitCost = 15.00m }
    ];

    /// <summary>
    /// Payments against single orders. The five Delivered orders (1, 2, 3, 8, 12) are paid in full;
    /// order 5 has one part payment of $100.00. Every other order is unpaid. Next payment: #7.
    /// </summary>
    public static List<Payment> Payments() =>
    [
        new Payment { Id = 1, OrderId = 1, PaymentDate = new DateTime(2026, 1, 9), Amount = 228.48m },
        new Payment { Id = 2, OrderId = 2, PaymentDate = new DateTime(2026, 1, 14), Amount = 209.48m },
        new Payment { Id = 3, OrderId = 3, PaymentDate = new DateTime(2026, 1, 19), Amount = 511.35m },
        new Payment { Id = 4, OrderId = 5, PaymentDate = new DateTime(2026, 1, 28), Amount = 100.00m },
        new Payment { Id = 5, OrderId = 8, PaymentDate = new DateTime(2026, 2, 9), Amount = 516.29m },
        new Payment { Id = 6, OrderId = 12, PaymentDate = new DateTime(2026, 2, 20), Amount = 385.75m }
    ];
}
