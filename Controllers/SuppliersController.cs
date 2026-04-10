using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Data;
using MormorDagnysApi.Dtos;
using MormorDagnysApi.Models;

namespace MormorDagnysApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly AppDbContext _context;

    public SuppliersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchSupplier([FromQuery] string name)
    {
        var suppliers = await _context.Suppliers
            .Include(s => s.SupplierRawMaterials)
                .ThenInclude(srm => srm.RawMaterial)
            .Where(s => s.Name.ToLower().Contains(name.ToLower()))
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Address,
                s.ContactPerson,
                s.PhoneNumber,
                s.Email,
                RawMaterials = s.SupplierRawMaterials.Select(srm => new
                {
                    srm.RawMaterialId,
                    srm.RawMaterial.ArticleNumber,
                    RawMaterialName = srm.RawMaterial.Name,
                    srm.PricePerKg
                })
            })
            .ToListAsync();

        if (!suppliers.Any())
        {
            return NotFound($"Ingen leverantör hittades.");
        }

        return Ok(suppliers);
    }

    [HttpPost("{supplierId}/rawmaterials")]
    public async Task<IActionResult> AddRawMaterialToSupplier(int supplierId, AddRawMaterialToSupplierDto dto)
    {
        var supplier = await _context.Suppliers.FindAsync(supplierId);

        if (supplier == null)
        {
            return NotFound("Leverantören finns inte.");
        }

        var rawMaterial = await _context.RawMaterials
            .FirstOrDefaultAsync(rm => rm.ArticleNumber == dto.ArticleNumber);

        if (rawMaterial == null)
        {
            rawMaterial = new RawMaterial
            {
                ArticleNumber = dto.ArticleNumber,
                Name = dto.Name
            };

            _context.RawMaterials.Add(rawMaterial);
            await _context.SaveChangesAsync();
        }

        var existingConnection = await _context.SupplierRawMaterials
            .FirstOrDefaultAsync(srm => srm.SupplierId == supplierId && srm.RawMaterialId == rawMaterial.Id);

        if (existingConnection != null)
        {
            return BadRequest("Denna råvara finns redan kopplad till leverantören.");
        }

        var supplierRawMaterial = new SupplierRawMaterial
        {
            SupplierId = supplierId,
            RawMaterialId = rawMaterial.Id,
            PricePerKg = dto.PricePerKg
        };

        _context.SupplierRawMaterials.Add(supplierRawMaterial);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Råvaran har lagts till hos leverantören.",
            SupplierId = supplierId,
            RawMaterialId = rawMaterial.Id
        });
    }

    [HttpPatch("{supplierId}/rawmaterials/{rawMaterialId}/price")]
    public async Task<IActionResult> UpdatePrice(int supplierId, int rawMaterialId, UpdatePriceDto dto)
    {
        var supplierRawMaterial = await _context.SupplierRawMaterials
            .FirstOrDefaultAsync(srm => srm.SupplierId == supplierId && srm.RawMaterialId == rawMaterialId);

        if (supplierRawMaterial == null)
        {
            return NotFound("Kopplingen mellan leverantör och råvara finns inte.");
        }

        supplierRawMaterial.PricePerKg = dto.PricePerKg;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Priset har uppdaterats.",
            SupplierId = supplierId,
            RawMaterialId = rawMaterialId,
            dto.PricePerKg
        });
    }
}