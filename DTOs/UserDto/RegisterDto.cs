using System.ComponentModel.DataAnnotations;

namespace LuxoraRestaurant.API.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "الاسم بالكامل مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 و 100 حرف")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب")]
        public string Address { get; set; } = string.Empty; // إضافة العنوان

        [EmailAddress(ErrorMessage = "صيغة الإيميل غير صحيحة")]
        public string Email { get; set; } = string.Empty; // إضافة الإيميل

        [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة السر يجب ألا تقل عن 6 أحرف")]
        [DataType(DataType.Password)]
        public string? Password { get; set; } // اختيارية (لو عايز يغيرها)
    }
}
