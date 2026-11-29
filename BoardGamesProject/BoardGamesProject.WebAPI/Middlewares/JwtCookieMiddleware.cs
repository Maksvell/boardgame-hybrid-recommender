using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IUserServices;
using System.IdentityModel.Tokens.Jwt;

namespace BoardGamesProject.WebAPI.Middlewares;

public class JwtCookieMiddleware(ITokenService tokenService) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var accessToken = context.Request.Cookies["AuthToken"];
        var refreshToken = context.Request.Cookies["RefreshToken"];

        if (!string.IsNullOrEmpty(accessToken) && !string.IsNullOrEmpty(refreshToken))
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.ReadJwtToken(accessToken);

            if (token != null)
            {
                var expirationTime = token.ValidTo;

                if (DateTime.UtcNow >= expirationTime.AddSeconds(-Constants.ACCESS_TOKEN_EXPIRY_TIME/2))
                {
                    var userId = token.Claims.FirstOrDefault(claim => claim.Type == "nameid")?.Value;

                    if (userId != null && await tokenService.IsRefreshTokenValidAsync(userId, refreshToken))
                    {
                        var newAccessToken = await tokenService.CreateTokenAsync(userId);

                        // поточний запит теж іде з новим токеном, інакше він отримав би 401
                        accessToken = newAccessToken;

                        context.Response.Cookies.Append("AuthToken", newAccessToken, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Strict
                        });
                    }
                }

                context.Request.Headers.Authorization = "Bearer " + accessToken;
            }
        }

        await next(context);
    }
}