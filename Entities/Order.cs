namespace LuxoraRestaurant.API.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Shipped, Delivered

        // ربط الطلب بالمستخدم اللي عمله
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        // تفاصيل الأصناف جوه الطلب
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
