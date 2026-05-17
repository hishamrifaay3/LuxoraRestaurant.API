namespace LuxoraRestaurant.API.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int MenuItemId { get; set; }
        public virtual MenuItem MenuItem { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; } // بنسجل السعر وقت الشراء عشان لو اتغير في المنيو بعدين
    }
}
