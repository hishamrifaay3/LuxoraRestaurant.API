using LuxoraRestaurant.API.DTOs;
using LuxoraRestaurant.API.Entities;
using LuxoraRestaurant.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LuxoraRestaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthService _authService;

        public AccountController(UserManager<ApplicationUser> userManager, IAuthService authService)
        {
            _userManager = userManager;
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            // 1. التحقق من أن الـ DTO ليس فارغاً (لتجنب مشاكل الـ Generator)
            if (registerDto == null)
                return BadRequest("Registration data is required.");

            if (ModelState.IsValid)
            {
                // 2. توليد اسم مستخدم فريد (Unique UserName)
                string initials = registerDto.FullName.Length >= 2
                    ? registerDto.FullName.Substring(0, 2).ToUpper()
                    : "LX";

                string uniqueUserName = $"{initials}-{DateTime.Now.Year}-{new Random().Next(1000, 9999)}";

                while (await _userManager.FindByNameAsync(uniqueUserName) != null)
                {
                    uniqueUserName = $"{initials}-{DateTime.Now.Year}-{new Random().Next(1000, 9999)}";
                }

                // 3. إنشاء كائن المستخدم
                var user = new ApplicationUser
                {
                    UserName = uniqueUserName,
                    PhoneNumber = registerDto.PhoneNumber,
                    Email = registerDto.Email,
                    FullName = registerDto.FullName,
                    Address = registerDto.Address
                };

                // 4. حفظ المستخدم في قاعدة البيانات مع كلمة المرور
                var result = await _userManager.CreateAsync(user, registerDto.Password);

                if (result.Succeeded)
                {
                    // 5. إضافة دور "Customer" افتراضياً للمستخدم الجديد
                    await _userManager.AddToRoleAsync(user, "Customer");

                    return Ok(new
                    {
                        Message = "User Registered Successfully!",
                        UserName = uniqueUserName
                    });
                }

                // إضافة أخطاء Identity إلى ModelState
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return BadRequest(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            // 1. التحقق من المدخلات
            if (loginDto == null)
                return BadRequest("Login data is required.");

            if (ModelState.IsValid)
            {
                // 2. البحث عن المستخدم بالإيميل
                var user = await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                    return Unauthorized("Invalid Email or Password.");

                // 3. التحقق من كلمة المرور
                var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
                if (!isPasswordValid)
                    return Unauthorized("Invalid Email or Password.");

                // 4. توليد الـ Token (تأكد أن الميثود في الخدمة Async)
                var token = await _authService.CreateToken(user);

                if (string.IsNullOrEmpty(token))
                    return StatusCode(500, "Error generating security token.");

                // 5. إرجاع البيانات بنجاح
                return Ok(new
                {
                    Token = token,
                    UserName = user.UserName,
                    FullName = user.FullName
                });
            }

            return BadRequest(ModelState);
        }
    }
}




//{
//    "fullName": "Ahmed",
//  "phoneNumber": "01025671299",
//  "address": "Mansoura",
//  "email": "ahmed@gmail.com",
//  "password": "Ahmed@123;;#"
//}
//{
//    "fullName": "Khaled",
//  "phoneNumber": "01024381279",
//  "address": "Alex",
//  "email": "khaled@gmail.com",
//  "password": "Khaled@123;;#"
//}
//{
//    "fullName": "Mai",
//  "phoneNumber": "010243816592",
//  "address": "Fayoum",
//  "email": "mai@gmail.com",
//  "password": "Mai@123;;#"
//}