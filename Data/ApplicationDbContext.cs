using LuxoraRestaurant.API.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LuxoraRestaurant.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // التأكد من وجود هذا الـ Constructor واستقباله للـ options وتمريرها للـ base
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100); // اسم القسم مش محتاج أكتر من 100 حرف

                entity.Property(c => c.Description)
                    .HasMaxLength(500);

                // تأمين إن مفيش قسمين ليهم نفس الاسم (Unique Index)
                entity.HasIndex(c => c.Name).IsUnique();
            });

            // --- قيود جدول MenuItem ---
            builder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(m => m.Price)
                    .HasColumnType("decimal(18,2)") // دقة السعر
                    .IsRequired();

                // علاقة One-to-Many
                // لو مسحت قسم، يمسح الأصناف اللي جواه (Cascade)
                // أو تقدر تخليها Restrict لو عايز تمنع مسح القسم لو فيه أصناف
                entity.HasOne(m => m.Category)
                    .WithMany(c => c.MenuItems)
                    .HasForeignKey(m => m.CategoryId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ضبط الدقة للسعر (Decimal Precision)
            builder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasColumnType("decimal(18,2)");

            // علاقة Order -> OrderItems (One to Many)
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            // علاقة OrderItem -> MenuItem
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany() // الصنف الواحد ممكن يظهر في OrderItems كتير
                .HasForeignKey(oi => oi.MenuItemId);


            builder.Entity<Review>(entity =>
            {
                // 1. تحديد قيود على التقييم ( Rating من 1 لـ 5 )
                // ملاحظة: الـ SQL بيفهم ده كـ Check Constraint
                entity.Property(r => r.Rating).IsRequired();

                // 2. تحديد طول التعليق
                entity.Property(r => r.Comment).HasMaxLength(500);

                // 3. علاقة Review -> User (واحد لمتعدد)
                entity.HasOne(r => r.User)
                      .WithMany(u => u.Reviews) // تأكد إنك ضفت ICollection<Review> في ApplicationUser
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Cascade); // لو اليوزر اتمسح، تقييماته تتمسح

                // 4. علاقة Review -> MenuItem (واحد لمتعدد)
                entity.HasOne(r => r.MenuItem)
                      .WithMany(m => m.Reviews) // تأكد إنك ضفت ICollection<Review> في MenuItem
                      .HasForeignKey(r => r.MenuItemId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
