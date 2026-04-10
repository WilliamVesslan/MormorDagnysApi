using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Data;

namespace MormorDagnysApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RawMaterialsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RawMaterialsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRawMaterials()
    {
        var rawMaterials = await _context.RawMaterials
            .Include(rm => rm.SupplierRawMaterials)
                .ThenInclude(srm => srm.Supplier)
            .Select(rm => new
            {
                rm.Id,
                rm.ArticleNumber,
                rm.Name,
                Suppliers = rm.SupplierRawMaterials.Select(srm => new
                {
                    srm.SupplierId,
                    SupplierName = srm.Supplier.Name,
                    srm.PricePerKg
                })
            })
            .ToListAsync();

        return Ok(rawMaterials);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchRawMaterial([FromQuery] string name)
    {
        var rawMaterials = await _context.RawMaterials
            .Include(rm => rm.SupplierRawMaterials)
                .ThenInclude(srm => srm.Supplier)
            .Where(rm => rm.Name.ToLower().Contains(name.ToLower()))
            .Select(rm => new
            {
                rm.Id,
                rm.ArticleNumber,
                rm.Name,
                Suppliers = rm.SupplierRawMaterials.Select(srm => new
                {
                    srm.SupplierId,
                    SupplierName = srm.Supplier.Name,
                    srm.PricePerKg
                })
            })
            .ToListAsync();

        if (!rawMaterials.Any())
        {
            return NotFound($"Ingen råvara hittades.");
        }

        return Ok(rawMaterials);
    }
}