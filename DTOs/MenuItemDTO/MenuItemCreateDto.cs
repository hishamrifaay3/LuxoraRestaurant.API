using System.ComponentModel.DataAnnotations;

namespace LuxoraRestaurant.API.DTOs.MenuItemDTO
{
    public class MenuItemCreateDto
    {
        [Required(ErrorMessage = "اسم الصنف مطلوب")]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0.1, 10000, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
        public decimal Price { get; set; }

        public IFormFile? ImageFile { get; set; }

        [Required]
        public int CategoryId { get; set; } // الربط مع القسم
    }
}
