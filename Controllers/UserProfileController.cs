using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.UserDto;
using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. عرض بيانات البروفايل الحالية
        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    u.Address
                })
                .FirstOrDefaultAsync();

            if (user == null) return NotFound("المستخدم غير موجود");

            return Ok(user);
        }

        // 2. تعديل البيانات الشخصية
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateDto dto)
        {
            if (dto == null) return BadRequest("بيانات التحديث مطلوبة");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null) return NotFound("المستخدم غير موجود");

            // تحديث الحقول فقط إذا تم إرسالها
            if (!string.IsNullOrWhiteSpace(dto.FullName)) user.FullName = dto.FullName;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) user.PhoneNumber = dto.PhoneNumber;
            if (!string.IsNullOrWhiteSpace(dto.Address)) user.Address = dto.Address;
            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
            {
                user.Email = dto.Email;
                user.UserName = dto.Email; // غالباً الـ UserName يكون هو الإيميل في Identity
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded) return BadRequest(result.Errors);

            return Ok(new { message = "تم تحديث البيانات بنجاح" });
        }

        // 3. عرض تاريخ طلبات اليوزر
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // تعديل الـ Select ليكون أكثر وضوحاً للـ Generator
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    o.TotalPrice,
                    o.Status,
                    // قمنا بتحديد البيانات بدقة لمنع الـ Circular Reference
                    OrderItems = o.OrderItems.Select(oi => new {
                        ItemName = oi.MenuItem.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.Price
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }
    }
}