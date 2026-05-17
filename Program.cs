using LuxoraRestaurant.API.Data;
using LuxoraRestaurant.API.Entities;
using LuxoraRestaurant.API.Services; // تأكد من اسم الـ namespace الخاص بـ AuthService
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace LuxoraRestaurant.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. إضافة الـ Controllers
            builder.Services.AddControllers();

            // 2. إعداد قاعدة البيانات (SQL Server)
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 3. إعداد نظام الهوية (ASP.NET Core Identity)
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false; // اختيار اختياري لتبسيط الباسورد
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 4. إعداد التوثيق باستخدام JWT Tokens
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("StrictTeamPolicy",
                    policy =>
                    {
                        policy.WithOrigins(
                                "https://luxora-restaurant.com", // دومين الشركة الحقيقي
                                "http://localhost:3000",        // جهاز زميلك بتاع الفرونت إند (React مثلاً)
                                "https://your-frontend-team.vercel.app" // لو رافعين الفرونت تجريبي
                              )
                              .AllowAnyMethod() // بيسمح بـ GET, POST, PUT, DELETE
                              .AllowAnyHeader() // بيسمح ببعت الـ Token في الهيدر
                              .AllowCredentials(); // لو هتبعت Cookies أو Tokens حساسة
                    });
            });

            // 5. تسجيل الـ Business Services
            // تأكد أنك أنشأت IAuthService و AuthService فعلياً
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IFileService, FileService>();

            // 6. إضافة Swagger (بشكل بسيط جداً بدون إعدادات الأمان المعقدة)
            // هنكتفي بيه بس عشان نشوف الـ Endpoints، والتوكن هنجربه في Postman
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddOpenApi();

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    // استبدل DbSeeder باسم الكلاس اللي أنت عملته
                    await DbSeeder.SeedRolesAndAdminAsync(services);
                    Console.WriteLine("Data Seeding Completed Successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred during seeding: {ex.Message}");
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
                });
            }
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            // الترتيب هنا إلزامي: Authentication قبل Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}



//{
//    "fullName": "hisham",
//  "email": "hisham@gmail.com",
//  "password": "Hi@1234;;#",
//  "address": "fayoum"
//}




