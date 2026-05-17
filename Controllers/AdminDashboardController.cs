using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.DashboardDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        // أضفنا ProduceResponseType عشان نساعد الـ Generator يفهم النوع اللي راجع
        [ProducesResponseType(typeof(DashboardStatsDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDashboardStats([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] string? status)
        {
            var query = _context.Orders.AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(o => o.OrderDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(o => o.OrderDate < toDate.Value.Date.AddDays(1));

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            // تنفيذ الاستعلامات بشكل منفصل لضمان استقرار الـ Build والـ Performance
            var totalRevenue = await query.SumAsync(o => o.TotalPrice);
            var totalOrdersCount = await query.CountAsync();

            var statusBreakdown = await query
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .Cast<object>().ToListAsync();

            var ordersList = await query
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.TotalPrice,
                    o.Status,
                    CustomerName = o.User.FullName,
                    CustomerEmail = o.User.Email
                }).Cast<object>().ToListAsync();

            // حل مشكلة الـ Top Products لتقليل التعقيد على الـ Generator
            var filteredOrderIds = await query.Select(o => o.Id).ToListAsync();

            var topProducts = await _context.OrderItems
                .Where(oi => filteredOrderIds.Contains(oi.OrderId))
                .GroupBy(oi => oi.MenuItem.Name)
                .Select(g => new {
                    ItemName = g.Key,
                    QuantitySold = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .Cast<object>().ToListAsync();

            var totalCustomers = await _context.Users.CountAsync();

            return Ok(new
            {
                TotalRevenue = totalRevenue,
                TotalOrdersCount = totalOrdersCount,
                StatusBreakdown = statusBreakdown,
                OrdersList = ordersList,
                TopProducts = topProducts,
                TotalRegisteredCustomers = totalCustomers
            });
        }
    }
}