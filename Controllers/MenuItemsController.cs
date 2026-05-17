using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.MenuItemDTO;
using LuxoraRestaurant.API.Entities;
using LuxoraRestaurant.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public MenuItemsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        [HttpGet("Filter")]
        public async Task<IActionResult> GetMenuItems(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] string? sortBy)
        {
            var query = _context.MenuItems.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Name.Contains(search) || m.Description.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(m => m.CategoryId == categoryId.Value);
            }

            query = sortBy switch
            {
                "price_asc" => query.OrderBy(m => m.Price),
                "price_desc" => query.OrderByDescending(m => m.Price),
                _ => query.OrderBy(m => m.Name)
            };

            // تعديل جوهري: نحدد البيانات اللي راجعة عشان نمنع الـ Circular Reference
            var items = await query.Select(m => new {
                m.Id,
                m.Name,
                m.Description,
                m.Price,
                m.ImageUrl,
                m.CategoryId
            }).ToListAsync();

            return Ok(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.MenuItems
                .AsNoTracking()
                .Select(item => new
                {
                    item.Id,
                    item.Name,
                    item.ImageUrl,
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ItemDetails(int id)
        {
            var item = await _context.MenuItems
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new
                {
                    m.Id,
                    m.Name,
                    m.Description,
                    m.Price,
                    m.ImageUrl,
                    // التعديل: التأكد من القيمة الافتراضية بشكل صريح
                    AverageRating = m.Reviews.Any() ? (double?)m.Reviews.Average(r => r.Rating) : 0.0
                })
                .FirstOrDefaultAsync();

            if (item == null) return NotFound("الصنف غير موجود");
            return Ok(item);
        }

        [Authorize(Roles = "Admin")] // تأمين الإضافة للأدمن فقط
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] MenuItemCreateDto dto)
        {
            if (dto == null) return BadRequest("Data is required");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string imageUrl = await _fileService.UploadImageAsync(dto.ImageFile, "items");

            var menuItem = new MenuItem
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                ImageUrl = imageUrl
            };

            await _context.MenuItems.AddAsync(menuItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إضافة الصنف بنجاح", path = imageUrl });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] MenuItemCreateDto dto)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null) return NotFound("الصنف غير موجود");

            if (dto.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(menuItem.ImageUrl))
                {
                    _fileService.DeleteImage(menuItem.ImageUrl);
                }
                menuItem.ImageUrl = await _fileService.UploadImageAsync(dto.ImageFile, "items");
            }

            menuItem.Name = dto.Name;
            menuItem.Description = dto.Description;
            menuItem.Price = dto.Price;
            menuItem.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
            return Ok(new { message = "تم تحديث الصنف بنجاح" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null) return NotFound("الصنف غير موجود");

            if (!string.IsNullOrEmpty(menuItem.ImageUrl))
            {
                _fileService.DeleteImage(menuItem.ImageUrl);
            }

            _context.MenuItems.Remove(menuItem);
            await _context.SaveChangesAsync();
            return Ok(new { message = "تم حذف الصنف بنجاح" });
        }
    }
}