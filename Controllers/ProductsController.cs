using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Data;
using MormorDagnysApi.Dtos;
using MormorDagnysApi.Models;

namespace MormorDagnysApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(AddProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            PricePerPiece = dto.PricePerPiece,
            Weight = dto.Weight,
            PackageSize = dto.PackageSize,
            BestBeforeDate = dto.BestBeforeDate,
            ManufactureDate = dto.ManufactureDate
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Produkten har lagts till.",
            product.Id,
            product.ProductName
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _context.Products
            .Select(p => new
            {
                p.Id,
                p.ProductName,
                p.PricePerPiece,
                p.Weight,
                p.PackageSize,
                p.BestBeforeDate,
                p.ManufactureDate
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _context.Products
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.ProductName,
                p.PricePerPiece,
                p.Weight,
                p.PackageSize,
                p.BestBeforeDate,
                p.ManufactureDate
            })
            .FirstOrDefaultAsync();

        if (product == null)
        {
            return NotFound("Produkten hittades inte.");
        }

        return Ok(product);
    }

    [HttpPatch("{id}/price")]
    public async Task<IActionResult> UpdateProductPrice(int id, UpdateProductPriceDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Produkten hittades inte.");
        }

        product.PricePerPiece = dto.PricePerPiece;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Produktpriset har uppdaterats.",
            product.Id,
            product.ProductName,
            product.PricePerPiece
        });
    }

    [HttpGet("{id}/customers")]
    public async Task<IActionResult> GetCustomersWhoBoughtProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.Order)
                    .ThenInclude(o => o.Customer)
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.ProductName,
                Customers = p.OrderItems
                    .Select(oi => new
                    {
                        oi.Order.Customer.Id,
                        oi.Order.Customer.StoreName,
                        oi.Order.Customer.ContactPerson,
                        oi.Order.OrderNumber,
                        oi.Order.OrderDate,
                        oi.Quantity,
                        oi.Price,
                        oi.TotalPrice
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (product == null)
        {
            return NotFound("Produkten hittades inte.");
        }

        return Ok(product);
    }
}