using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Identity;

namespace LuxoraRestaurant.API.Data
{
    public class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // جلب الخدمات المطلوبة من الـ Service Provider
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = service.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. إنشاء الرتب (Roles) إذا لم تكن موجودة
            string[] roles = { "Admin", "Customer", "Cashier", "DeliveryWorker" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. إنشاء مستخدم Admin افتراضي
            var adminEmail = "hisham@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                // اليوزر مش موجود، هنكريته
                var newUser = new ApplicationUser
                {
                    FullName = "HisahmRifaay",
                    UserName = "hisham_admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                // كلمة المرور يجب أن تحتوي على حرف كبير، حرف صغير، رقم، ورمز
                var result = await userManager.CreateAsync(newUser, "Admin@123");

                if (result.Succeeded)
                {
                    // 3. ربط المستخدم برتبة Admin
                    await userManager.AddToRoleAsync(newUser, "Admin");
                }
            }
            else
            {
                // اليوزر موجود، نتأكد فقط أنه يمتلك الرتبة
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}