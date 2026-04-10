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
    }
}