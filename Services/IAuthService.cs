using LuxoraRestaurant.API.Entities;

namespace LuxoraRestaurant.API.Services
{
    public interface IAuthService
    {
        Task<string> CreateToken(ApplicationUser user);
    }
}
