namespace LuxoraRestaurant.API.DTOs.OrderDto
{
    public class OrderCreateDto
    {
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
