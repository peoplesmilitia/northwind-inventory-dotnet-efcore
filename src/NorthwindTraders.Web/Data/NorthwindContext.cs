using Microsoft.EntityFrameworkCore;
using NorthwindTraders.Web.Models;

namespace NorthwindTraders.Web.Data;

public class NorthwindContext(DbContextOptions<NorthwindContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentLine> ShipmentLines => Set<ShipmentLine>();
    public DbSet<Payment> Payments => Set<Payment>();

    // ─────────────────────────────────────────────────────────────────
    // Auto-update RowVersion on save (mimics SQL Server [Timestamp]).
    // With Guid concurrency tokens the application is responsible for
    // assigning a new value on each update. These overrides handle that
    // so services only need to catch DbUpdateConcurrencyException.
    // ─────────────────────────────────────────────────────────────────

    public override int SaveChanges()
    {
        UpdateRowVersions();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateRowVersions();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateRowVersions();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateRowVersions();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void UpdateRowVersions()
    {
        var entries = ChangeTracker.Entries().ToList();

        // A saved line change always takes its order's row into the save, so two clerks
        // changing the same order conflict even when the order's totals come out the same.
        var ordersWithLineChanges = entries
            .Where(e => e.Entity is OrderDetail && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => ((OrderDetail)e.Entity).OrderId)
            .ToHashSet();

        foreach (var entry in entries)
        {
            if (entry.Entity is Product p && entry.State == EntityState.Modified)
                p.RowVersion = Guid.NewGuid();
            else if (entry.Entity is Order o && (entry.State == EntityState.Modified
                     || (entry.State == EntityState.Unchanged && ordersWithLineChanges.Contains(o.Id))))
                o.RowVersion = Guid.NewGuid();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // -----------------------------------------------------------------
        // Composite key for OrderDetail
        // -----------------------------------------------------------------
        modelBuilder.Entity<OrderDetail>()
            .HasKey(od => new { od.OrderId, od.ProductId });
        modelBuilder.Entity<ShipmentLine>()
            .HasKey(sl => new { sl.ShipmentId, sl.ProductId });

        // -----------------------------------------------------------------
        // Concurrency tokens (RowVersion)
        // Using Guid as concurrency token -- works with SQLite (no auto-generation needed).
        // EF Core adds RowVersion to the WHERE clause on UPDATE.
        // If the value has changed since read, DbUpdateConcurrencyException is thrown.
        // -----------------------------------------------------------------
        modelBuilder.Entity<Product>()
            .Property(p => p.RowVersion)
            .IsConcurrencyToken();

        modelBuilder.Entity<Order>()
            .Property(o => o.RowVersion)
            .IsConcurrencyToken();

        // -----------------------------------------------------------------
        // Relationships
        // -----------------------------------------------------------------
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(p => p.SupplierId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(od => od.OrderId);

        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Product)
            .WithMany()
            .HasForeignKey(od => od.ProductId);

        modelBuilder.Entity<Shipment>()
            .HasOne(sh => sh.Supplier)
            .WithMany()
            .HasForeignKey(sh => sh.SupplierId);

        modelBuilder.Entity<ShipmentLine>()
            .HasOne(sl => sl.Shipment)
            .WithMany(sh => sh.Lines)
            .HasForeignKey(sl => sl.ShipmentId);

        modelBuilder.Entity<ShipmentLine>()
            .HasOne(sl => sl.Product)
            .WithMany()
            .HasForeignKey(sl => sl.ProductId);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId);

        // -----------------------------------------------------------------
        // Seed Data (Data/SeedData.cs — the reset page puts the same rows back)
        // -----------------------------------------------------------------
        modelBuilder.Entity<Category>().HasData(SeedData.Categories());
        modelBuilder.Entity<Supplier>().HasData(SeedData.Suppliers());
        modelBuilder.Entity<Product>().HasData(SeedData.Products());
        modelBuilder.Entity<Customer>().HasData(SeedData.Customers());
        modelBuilder.Entity<Order>().HasData(SeedData.Orders());
        modelBuilder.Entity<OrderDetail>().HasData(SeedData.OrderDetails());
        modelBuilder.Entity<Shipment>().HasData(SeedData.Shipments());
        modelBuilder.Entity<ShipmentLine>().HasData(SeedData.ShipmentLines());
        modelBuilder.Entity<Payment>().HasData(SeedData.Payments());
    }
}
