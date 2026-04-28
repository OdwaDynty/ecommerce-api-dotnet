using ECommerceAPI.Data;
using ECommerceAPI.Models;
using ECommerceAPI.DTOs;
using Microsoft.EntityFrameworkCore;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<object> CreateOrder(int userId, CreateOrderDto dto)
    {
        if (dto.Items == null || !dto.Items.Any())
            throw new Exception("Order must have items");

        var order = new Order
        {
            UserId = userId,
            Items = new List<OrderItem>()
        };

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);

            if (product == null)
                throw new Exception($"Product {item.ProductId} not found");

            if (product.Stock < item.Quantity)
                throw new Exception("Not enough stock");

            product.Stock -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                Price = product.Price
            });

            total += product.Price * item.Quantity;
        }

        order.TotalAmount = total;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return new
        {
            order.Id,
            order.TotalAmount
        };
    }

    public async Task<List<object>> GetUserOrders(int userId)
    {
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .Select(o => new
            {
                o.Id,
                o.CreatedAt,
                o.TotalAmount,
                Items = o.Items.Select(i => new
                {
                    i.ProductId,
                    i.Quantity,
                    i.Price
                })
            })
            .ToListAsync();

        return orders.Cast<object>().ToList();
    }
}