using Microsoft.AspNetCore.Identity;

namespace LuxoraRestaurant.API.Entities
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int LoyaltyPoints { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
