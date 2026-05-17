using System.ComponentModel.DataAnnotations;

namespace LuxoraRestaurant.API.DTOs.UserDto
{
    public class UserUpdateDto
    {
        [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 و 100 حرف")]
        public string? FullName { get; set; } 

        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        public string? PhoneNumber { get; set; } 

        [Required(ErrorMessage = "العنوان مطلوب")]
        public string? Address { get; set; }

        [EmailAddress(ErrorMessage = "صيغة الإيميل غير صحيحة")]
        public string? Email { get; set; }

        [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة السر يجب ألا تقل عن 6 أحرف")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; } // اختيارية (لو عايز يغيرها)
    }
}
