using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Models;

namespace MormorDagnysApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();
    public DbSet<SupplierRawMaterial> SupplierRawMaterials => Set<SupplierRawMaterial>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SupplierRawMaterial>()
            .HasKey(srm => new { srm.SupplierId, srm.RawMaterialId });

        modelBuilder.Entity<SupplierRawMaterial>()
            .HasOne(srm => srm.Supplier)
            .WithMany(s => s.SupplierRawMaterials)
            .HasForeignKey(srm => srm.SupplierId);

        modelBuilder.Entity<SupplierRawMaterial>()
            .HasOne(srm => srm.RawMaterial)
            .WithMany(rm => rm.SupplierRawMaterials)
            .HasForeignKey(srm => srm.RawMaterialId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);
    }
}