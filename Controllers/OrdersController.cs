using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.OrderDto;
using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LuxoraRestaurant.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto dto)
        {
            if (dto == null || dto.Items == null || !dto.Items.Any())
                return BadRequest("لا يمكن إرسال طلب فارغ");

            var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(UserId)) return Unauthorized();

            var order = new Order
            {
                UserId = UserId,
                OrderDate = DateTime.Now,
                Status = "Pending",
                OrderItems = new List<OrderItem>()
            };

            decimal totalAmount = 0;
            foreach (var item in dto.Items)
            {
                var menuItem = await _context.MenuItems.FindAsync(item.MenuItemId);
                if (menuItem == null)
                    return BadRequest($"الصنف رقم {item.MenuItemId} غير موجود في المنيو");

                var orderItem = new OrderItem
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    Price = menuItem.Price
                };

                order.OrderItems.Add(orderItem);
                totalAmount += (menuItem.Price * item.Quantity);
            }

            order.TotalPrice = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "تم تسجيل طلبك بنجاح!",
                OrderId = order.Id,
                Total = totalAmount
            });
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new {
                    o.Id,
                    o.OrderDate,
                    o.TotalPrice,
                    o.Status,
                    ItemsCount = o.OrderItems.Count,
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Id == id && o.UserId == userId)
                .Select(o => new {
                    OrderId = o.Id,
                    Date = o.OrderDate,
                    Total = o.TotalPrice,
                    Status = o.Status,
                    Items = o.OrderItems.Select(oi => new {
                        ProductName = oi.MenuItem.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.Price,
                        SubTotal = oi.Price * oi.Quantity,
                        ImageUrl = oi.MenuItem.ImageUrl
                    })
                })
                .FirstOrDefaultAsync();

            if (order == null) return NotFound("الطلب غير موجود أو غير تابع لك");

            return Ok(order);
        }

        [Authorize(Roles = "Admin,Cashier,DeliveryWorker")]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            var allowedStatuses = new[] { "Pending", "Shipped", "Delivered", "Cancelled" };
            if (!allowedStatuses.Contains(newStatus)) return BadRequest("حالة غير صالحة");

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"تم تغيير حالة الطلب إلى {newStatus}" });
        }

        // تم تحويل الميثود لـ Private عشان الـ Generator ميتلخبطش فيها كأنها Action
        // وتم تعديل الـ Return Type ليكون Class واضح
        [Authorize(Roles = "Admin,Cashier")]
        [HttpPut("{id:int}/items")]
        public async Task<IActionResult> UpdateOrderItems(int id, [FromBody] List<OrderItemDto> newItems)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound("الطلب غير موجود");

            if (order.Status != "Pending")
                return BadRequest("لا يمكن تعديل الطلب بعد البدء في تنفيذه أو شحنه");

            _context.OrderItems.RemoveRange(order.OrderItems);

            decimal total = 0;
            foreach (var item in newItems)
            {
                var menuItem = await _context.MenuItems.FindAsync(item.MenuItemId);
                if (menuItem == null) return BadRequest($"الصنف رقم {item.MenuItemId} غير موجود");

                order.OrderItems.Add(new OrderItem
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    Price = menuItem.Price
                });
                total += menuItem.Price * item.Quantity;
            }

            order.TotalPrice = total;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "تم تحديث محتوى الطلب بنجاح" });
        }
    }
}