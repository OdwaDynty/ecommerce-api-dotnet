using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly OrderService _orderService;

    public OrdersController(AppDbContext context, OrderService orderService)
    {
        _context = context;
        _orderService = orderService;
    }

    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        try
        {
            var userId = int.Parse(User.FindFirst("id").Value);

            var result = await _orderService.CreateOrder(userId, dto);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = int.Parse(User.FindFirst("id").Value);

        var orders = await _orderService.GetUserOrders(userId);

        return Ok(orders);
    }



    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _context.Orders
            .Select(o => new
            {
                o.Id,
                o.UserId,
                o.CreatedAt,
                o.TotalAmount
            })
            .ToListAsync();

        return Ok(orders);
    }

}