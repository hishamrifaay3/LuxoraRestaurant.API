using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.DTOs.CategoryDTO;
using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // استخدمنا Select عشان نكسر الـ Circular Reference ونرجع الداتا اللي محتاجينها بس
            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new {
                    c.Id,
                    c.Name,
                    c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // يفضل تخليها للأدمن بس
        public async Task<IActionResult> Create([FromBody] CategoryCreateDto categoryDto)
        {
            if (categoryDto == null) return BadRequest("Data is required");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _context.Categories.AnyAsync(c => c.Name == categoryDto.Name))
                return BadRequest("هذا القسم موجود بالفعل");

            var category = new Category
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إضافة القسم بنجاح", id = category.Id });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new {
                    c.Id,
                    c.Name,
                    c.Description
                })
                .FirstOrDefaultAsync();

            if (category == null) return NotFound("القسم غير موجود");
            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryCreateDto dto)
        {
            if (dto == null) return BadRequest("Data is required");

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound("القسم غير موجود");

            category.Name = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();
            return Ok(new { message = "تم التعديل بنجاح" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound("القسم غير موجود");

            // تأكد إن القسم مش جواه أصناف (MenuItems) قبل الحذف لو عايز أمان أكتر
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok(new { message = "تم حذف القسم بنجاح" });
        }
    }
}