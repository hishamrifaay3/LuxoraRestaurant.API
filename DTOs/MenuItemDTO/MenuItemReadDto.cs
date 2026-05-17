namespace LuxoraRestaurant.API.DTOs.MenuItemDTO
{
    public class MenuItemReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string CategoryName { get; set; } // هنجيب اسم القسم بس بدل الكائن كله
    }
}
