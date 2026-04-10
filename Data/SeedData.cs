using MormorDagnysApi.Models;

namespace MormorDagnysApi.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Suppliers.Any() || context.RawMaterials.Any() || context.SupplierRawMaterials.Any())
        {
            return;
        }

        var suppliers = new List<Supplier>
        {
            new Supplier
            {
                Name = "Skåne Mjöl AB",
                Address = "Mjölgatan 1, Malmö",
                ContactPerson = "William Nilsson",
                PhoneNumber = "040-111111",
                Email = "william@skanemjol.se"
            },
            new Supplier
            {
                Name = "Nordic Socker",
                Address = "Sockervägen 2, Lund",
                ContactPerson = "Udo Dirkschneider",
                PhoneNumber = "046-222222",
                Email = "udo@nordicsocker.se"
            },
            new Supplier
            {
                Name = "Frö & Kärnor Sverige",
                Address = "Frögatan 3, Helsingborg",
                ContactPerson = "Ernst Kirchsteiger",
                PhoneNumber = "042-333333",
                Email = "ernst@frokarnor.se"
            }
        };

        var rawMaterials = new List<RawMaterial>
        {
            new RawMaterial { ArticleNumber = "RM001", Name = "Vetemjöl" },
            new RawMaterial { ArticleNumber = "RM002", Name = "Socker" },
            new RawMaterial { ArticleNumber = "RM003", Name = "Kardemumma" },
            new RawMaterial { ArticleNumber = "RM004", Name = "Mandel" },
            new RawMaterial { ArticleNumber = "RM005", Name = "Solrosfrön" }
        };

        context.Suppliers.AddRange(suppliers);
        context.RawMaterials.AddRange(rawMaterials);
        context.SaveChanges();

        var supplierRawMaterials = new List<SupplierRawMaterial>
        {
            new SupplierRawMaterial
            {
                SupplierId = suppliers[0].Id,
                RawMaterialId = rawMaterials[0].Id,
                PricePerKg = 14.90m
            },
            new SupplierRawMaterial
            {
                SupplierId = suppliers[1].Id,
                RawMaterialId = rawMaterials[1].Id,
                PricePerKg = 18.50m
            },
            new SupplierRawMaterial
            {
                SupplierId = suppliers[1].Id,
                RawMaterialId = rawMaterials[2].Id,
                PricePerKg = 220.00m
            },
            new SupplierRawMaterial
            {
                SupplierId = suppliers[2].Id,
                RawMaterialId = rawMaterials[3].Id,
                PricePerKg = 95.00m
            },
            new SupplierRawMaterial
            {
                SupplierId = suppliers[2].Id,
                RawMaterialId = rawMaterials[4].Id,
                PricePerKg = 34.00m
            },
            new SupplierRawMaterial
            {
                SupplierId = suppliers[1].Id,
                RawMaterialId = rawMaterials[0].Id,
                PricePerKg = 15.50m
            }
        };

        context.SupplierRawMaterials.AddRange(supplierRawMaterials);
        context.SaveChanges();
    }
}