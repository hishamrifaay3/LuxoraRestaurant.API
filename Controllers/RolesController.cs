using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // حماية قصوى: للأدمن فقط
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // 1. إضافة رول جديدة (مثلاً: "Chef", "Delivery")
        [HttpPost("create")]
        public async Task<IActionResult> CreateRole([FromBody] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return BadRequest("اسم الرول مطلوب");

            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (roleExists) return BadRequest("هذه الرول موجودة بالفعل");

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded) return Ok($"تم إنشاء الرول {roleName} بنجاح");

            return BadRequest(result.Errors);
        }

        // 2. حذف رول
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRole([FromBody] string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null) return NotFound("الرول غير موجودة");

            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded) return Ok($"تم حذف الرول {roleName} بنجاح");

            return BadRequest(result.Errors);
        }

        // 3. عرض كل الرولز اللي في السيستم
        [HttpGet("all")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return Ok(roles);
        }

        // 4. إسناد رول ليوزر معين (Assign Role to User)
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("المستخدم غير موجود");

            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists) return BadRequest("الرول المحددة غير موجودة");

            var result = await _userManager.AddToRoleAsync(user, roleName);
            if (result.Succeeded) return Ok($"تم إضافة المستخدم {email} إلى رتبة {roleName}");

            return BadRequest("المستخدم يمتلك هذه الرتبة بالفعل أو حدث خطأ");
        }

        // 5. سحب رول من يوزر (Remove Role from User)
        [HttpPost("remove")]
        public async Task<IActionResult> RemoveRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("المستخدم غير موجود");

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            if (result.Succeeded) return Ok($"تم سحب رتبة {roleName} من المستخدم {email}");

            return BadRequest("حدث خطأ أثناء سحب الرتبة");
        }
    }
}