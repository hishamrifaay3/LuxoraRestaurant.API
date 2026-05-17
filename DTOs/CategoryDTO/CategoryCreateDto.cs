using System.ComponentModel.DataAnnotations;

namespace LuxoraRestaurant.API.DTOs.CategoryDTO
{
    public class CategoryCreateDto
    {
        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 و 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "الوصف لا يمكن أن يتجاوز 500 حرف")]
        public string? Description { get; set; }
    }
}
