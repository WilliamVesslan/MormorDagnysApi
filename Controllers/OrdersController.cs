using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MormorDagnysApi.Data;
using MormorDagnysApi.Dtos;
using MormorDagnysApi.Models;

namespace MormorDagnysApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddOrder(AddOrderDto dto)
    {
        var customer = await _context.Customers.FindAsync(dto.CustomerId);

        if (customer == null)
        {
            return NotFound("Kunden hittades inte.");
        }

        var order = new Order
        {
            OrderDate = dto.OrderDate,
            OrderNumber = dto.OrderNumber,
            CustomerId = dto.CustomerId
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var item in dto.OrderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);

            if (product == null)
            {
                return NotFound($"Produkten med id {item.ProductId} hittades inte.");
            }

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Quantity,
                Price = product.PricePerPiece,
                TotalPrice = product.PricePerPiece * item.Quantity
            };

            _context.OrderItems.Add(orderItem);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Beställningen har lagts till.",
            order.Id,
            order.OrderNumber
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] string? orderNumber, [FromQuery] DateTime? orderDate)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(orderNumber))
        {
            query = query.Where(o => o.OrderNumber.Contains(orderNumber));
        }

        if (orderDate.HasValue)
        {
            query = query.Where(o => o.OrderDate.Date == orderDate.Value.Date);
        }

        var orders = await query
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.OrderDate,
                CustomerName = o.Customer.StoreName,
                OrderItems = o.OrderItems.Select(oi => new
                {
                    oi.ProductId,
                    ProductName = oi.Product.ProductName,
                    oi.Quantity,
                    oi.Price,
                    oi.TotalPrice
                })
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.Id == id)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.OrderDate,
                Customer = new
                {
                    o.Customer.Id,
                    o.Customer.StoreName,
                    o.Customer.Phone,
                    o.Customer.Email,
                    o.Customer.ContactPerson
                },
                OrderItems = o.OrderItems.Select(oi => new
                {
                    oi.ProductId,
                    ProductName = oi.Product.ProductName,
                    oi.Quantity,
                    oi.Price,
                    oi.TotalPrice
                })
            })
            .FirstOrDefaultAsync();

        if (order == null)
        {
            return NotFound("Beställningen hittades inte.");
        }

        return Ok(order);
    }
}