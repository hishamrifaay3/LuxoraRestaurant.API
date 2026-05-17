using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.ReviewDto;
using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] ReviewCreateDto dto)
        {
            if (dto == null) return BadRequest("Data is required.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. التأكد إن اليوزر اشترى الصنف ده قبل كدة
            var hasPurchased = await _context.Orders
                .AnyAsync(o => o.UserId == userId &&
                               o.OrderItems.Any(oi => oi.MenuItemId == dto.MenuItemId));

            if (!hasPurchased)
            {
                return BadRequest("عذراً، لا يمكنك تقييم صنف لم تقم بشرائه مسبقاً.");
            }

            // 2. التأكد إنه ملقيمش الصنف ده قبل كدة
            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.MenuItemId == dto.MenuItemId);

            if (alreadyReviewed)
            {
                return BadRequest("لقد قمت بتقييم هذا الصنف بالفعل.");
            }

            // 3. التحقق من قيمة التقييم
            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return BadRequest("التقييم يجب أن يكون بين 1 و 5 نجوم.");
            }

            // 4. حفظ التقييم
            var review = new Review
            {
                UserId = userId!,
                MenuItemId = dto.MenuItemId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return Ok(new { message = "شكراً لتقييمك! تم حفظ رأيك بنجاح." });
        }

        [AllowAnonymous]
        [HttpGet("item/{menuItemId:int}")]
        public async Task<IActionResult> GetItemReviews(int menuItemId)
        {
            // جلب البيانات بدون Formatting في الـ SQL
            var rawReviews = await _context.Reviews
                .AsNoTracking()
                .Where(r => r.MenuItemId == menuItemId)
                .Include(r => r.User)
                .Select(r => new
                {
                    r.Id,
                    CustomerName = r.User.FullName,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt // نجلب التاريخ كـ DateTime
                })
                .ToListAsync();

            // التنسيق يتم هنا (In-Memory) لضمان نجاح الـ Build والـ Swagger
            var formattedReviews = rawReviews.Select(r => new
            {
                r.Id,
                r.CustomerName,
                r.Rating,
                r.Comment,
                Date = r.CreatedAt.ToString("yyyy-MM-dd")
            });

            return Ok(formattedReviews);
        }
    }
}