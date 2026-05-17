using System.ComponentModel.DataAnnotations;

namespace LuxoraRestaurant.API.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // التوقيتات بتدي احترافية عالية للمتابعة (Audit Logs)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
