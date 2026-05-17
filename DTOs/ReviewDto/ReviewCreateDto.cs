namespace LuxoraRestaurant.API.DTOs.ReviewDto
{
    public class ReviewCreateDto
    {
        public int MenuItemId { get; set; }
        public int Rating { get; set; } // من 1 لـ 5
        public string Comment { get; set; } = string.Empty;
    }
}
