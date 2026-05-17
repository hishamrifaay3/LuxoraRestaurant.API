namespace LuxoraRestaurant.API.Entities
{
    public class Review
    {
        public int Id { get; set; }

        // التقييم من 1 لـ 5
        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // العلاقة مع المستخدم
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        // العلاقة مع الصنف (الأكلة)
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;
    }
}
