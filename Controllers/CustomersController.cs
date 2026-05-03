using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Data;
using MormorDagnysApi.Dtos;
using MormorDagnysApi.Models;

namespace MormorDagnysApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CustomersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddCustomer(AddCustomerDto dto)
    {
        var customer = new Customer
        {
            StoreName = dto.StoreName,
            Phone = dto.Phone,
            Email = dto.Email,
            ContactPerson = dto.ContactPerson,
            DeliveryAddress = dto.DeliveryAddress,
            BillingAddress = dto.BillingAddress
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Kunden har lagts till.",
            customer.Id,
            customer.StoreName
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _context.Customers
            .Select(c => new
            {
                c.Id,
                c.StoreName,
                c.Phone,
                c.Email,
                c.ContactPerson,
                c.DeliveryAddress,
                c.BillingAddress
            })
            .ToListAsync();

        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Orders)
                .ThenInclude(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.StoreName,
                c.Phone,
                c.Email,
                c.ContactPerson,
                c.DeliveryAddress,
                c.BillingAddress,
                Orders = c.Orders.Select(o => new
                {
                    o.Id,
                    o.OrderNumber,
                    o.OrderDate,
                    OrderItems = o.OrderItems.Select(oi => new
                    {
                        oi.ProductId,
                        ProductName = oi.Product.ProductName,
                        oi.Quantity,
                        oi.Price,
                        oi.TotalPrice
                    })
                })
            })
            .FirstOrDefaultAsync();

        if (customer == null)
        {
            return NotFound("Kunden hittades inte.");
        }

        return Ok(customer);
    }

    [HttpPatch("{id}/contactperson")]
    public async Task<IActionResult> UpdateContactPerson(int id, UpdateCustomerContactPersonDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound("Kunden hittades inte.");
        }

        customer.ContactPerson = dto.ContactPerson;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Kontaktpersonen har uppdaterats.",
            customer.Id,
            customer.StoreName,
            customer.ContactPerson
        });
    }
}