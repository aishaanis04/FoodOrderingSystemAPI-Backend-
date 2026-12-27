using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodOrderingSystemAPI.Data;
using FoodOrderingSystemAPI.DTOs;
using FoodOrderingSystemAPI.Models;

namespace FoodOrderingSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly FoodDbContext _context;

        public OrdersController(FoodDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(PlaceOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("Cart is empty.");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                DeliveryAddress = dto.DeliveryAddress,
                Phone = dto.Phone,
                OrderItems = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in dto.Items)
            {
                if (item.Quantity < 1)
                    return BadRequest("Quantity must be at least 1.");

                var food = await _context.FoodItems.FindAsync(item.FoodItemId);
                if (food == null || !food.IsAvailable)
                    return BadRequest($"Food item {item.FoodItemId} is not available.");

                order.OrderItems.Add(new OrderItem
                {
                    FoodItemId = food.FoodItemId,
                    Quantity = item.Quantity,
                    UnitPrice = food.Price
                });

                total += food.Price * item.Quantity;
            }

            order.TotalAmount = total;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderId, order.TotalAmount, order.Status });
        }

        [HttpGet("my")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.DeliveryAddress,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.FoodItem.Name,
                        i.Quantity,
                        i.UnitPrice
                    })
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllOrders()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    CustomerName = o.User.FullName,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.DeliveryAddress,
                    o.Phone,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.FoodItem.Name,
                        i.Quantity,
                        i.UnitPrice
                    })
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDto dto)
        {
            var allowed = new[] { "Pending", "Preparing", "Delivered", "Cancelled" };
            if (!allowed.Contains(dto.Status))
                return BadRequest("Invalid status.");

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = dto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}