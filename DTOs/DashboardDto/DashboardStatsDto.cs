namespace LuxoraRestaurant.API.DTOs.DashboardDto
{
    public class DashboardStatsDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrdersCount { get; set; }
        public List<object> StatusBreakdown { get; set; }
        public List<object> OrdersList { get; set; }
        public List<object> TopProducts { get; set; }
        public int TotalRegisteredCustomers { get; set; }
    }
}
