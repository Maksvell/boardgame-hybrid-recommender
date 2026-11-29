using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BusinessLogicLayer.Services.UserServices;

public class TokenService(IConfiguration config, UserManager<User> userManager) : ITokenService
{
    public async Task<string> CreateTokenAsync(User user)
    {
        var tokenKey = config["tokenKey"] ?? throw new Exception("Cannot access tokemKey from appsettings");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!)
        };

        var roles = await userManager.GetRolesAsync(user);

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(Constants.ACCESS_TOKEN_EXPIRY_TIME),
            SigningCredentials = creds
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    public async Task<string> CreateTokenAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId) ?? throw new ObjectNotFoundException(typeof(User));

        return await CreateTokenAsync(user);
    }

    public async Task<string> GenerateRefreshTokenAsync(User user)
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        var refreshToken = Convert.ToBase64String(randomNumber);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Constants.REFRESH_TOKEN_EXPIRY_TIME);
        
        await userManager.UpdateAsync(user);

        return refreshToken;
    }

    public async Task<bool> IsRefreshTokenValidAsync(string userId, string refreshToken)
    {
        var user = await userManager.FindByIdAsync(userId) ?? throw new ObjectNotFoundException(typeof(User));

        return user.RefreshToken != null &&
        user.RefreshToken.Equals(refreshToken) &&
        user.RefreshTokenExpiryTime.HasValue &&
        user.RefreshTokenExpiryTime > DateTime.UtcNow;
    }
}