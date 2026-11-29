using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Interfaces.IUserServices;

public interface ITokenService
{
    Task<string> CreateTokenAsync(User user);
    Task<string> CreateTokenAsync(string userId);
    Task<string> GenerateRefreshTokenAsync(User user);
    Task<bool> IsRefreshTokenValidAsync(string userId, string refreshToken);
}