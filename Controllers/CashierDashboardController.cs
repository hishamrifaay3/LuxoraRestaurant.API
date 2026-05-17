using LuxoraRestaurant.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CashierDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CashierDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("today-orders")]
        public async Task<IActionResult> GetTodayOrders([FromQuery] string? status)
        {
            var today = DateTime.Today;

            // 1. جلب البيانات الخام من القاعدة أولاً (بدون تنسيق الوقت داخل الـ Select)
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.OrderDate.Date == today);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var rawOrders = await query
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate, // بنجيب التاريخ كـ DateTime خام
                    o.TotalPrice,
                    o.Status,
                    CustomerName = o.User.FullName,
                    CustomerPhone = o.User.PhoneNumber,
                    ItemsSummary = o.OrderItems.Select(oi => new {
                        ItemName = oi.MenuItem.Name,
                        oi.Quantity
                    }).ToList()
                })
                .ToListAsync();

            // 2. التنسيق (Formatting) بيتم هنا في الـ Memory بعد ما الداتا جت
            var formattedOrders = rawOrders.Select(o => new
            {
                o.Id,
                Time = o.OrderDate.ToString("HH:mm tt"), // دلوقتي التنسيق سليم ومش هيضرب Build
                o.TotalPrice,
                o.Status,
                o.CustomerName,
                o.CustomerPhone,
                o.ItemsSummary
            });

            return Ok(new
            {
                Date = today.ToShortDateString(),
                TotalOrdersToday = rawOrders.Count,
                Orders = formattedOrders
            });
        }
    }
}