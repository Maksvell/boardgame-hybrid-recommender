using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BoardGamesProject.WebAPI.Middlewares;
using BusinessLogicLayer.Interfaces.IUserServices;
using Microsoft.AspNetCore.Http;

namespace BoardGamesProject.Tests.Api;

/// <summary>
/// Автоматичне оновлення токена доступу проміжним обробником (FR-02, NFR-07).
/// </summary>
public class JwtCookieMiddlewareTests
{
    private readonly Mock<ITokenService> tokenService = new();

    private static string CreateToken(DateTime expires) =>
        new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            claims: [new Claim("nameid", "5")],
            notBefore: expires.AddDays(-7),
            expires: expires));

    private static DefaultHttpContext CreateContext(string accessToken)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers.Cookie = $"AuthToken={accessToken}; RefreshToken=refresh";
        return context;
    }

    [Fact]
    public async Task ExpiredAccessToken_ValidRefreshToken_CurrentRequestUsesNewToken()
    {
        tokenService.Setup(s => s.IsRefreshTokenValidAsync("5", "refresh")).ReturnsAsync(true);
        tokenService.Setup(s => s.CreateTokenAsync("5")).ReturnsAsync("new-token");
        var context = CreateContext(CreateToken(DateTime.UtcNow.AddHours(-1)));
        string? authorization = null;

        await new JwtCookieMiddleware(tokenService.Object).InvokeAsync(context, ctx =>
        {
            authorization = ctx.Request.Headers.Authorization;
            return Task.CompletedTask;
        });

        Assert.Equal("Bearer new-token", authorization);
        var setCookie = context.Response.Headers.SetCookie.ToString().ToLowerInvariant();
        Assert.Contains("authtoken=new-token", setCookie);
        Assert.Contains("httponly", setCookie);
        Assert.Contains("secure", setCookie);
        Assert.Contains("samesite=strict", setCookie);
    }

    [Fact]
    public async Task ValidAccessToken_IsPassedWithoutRefresh()
    {
        var token = CreateToken(DateTime.UtcNow.AddDays(6));
        var context = CreateContext(token);
        string? authorization = null;

        await new JwtCookieMiddleware(tokenService.Object).InvokeAsync(context, ctx =>
        {
            authorization = ctx.Request.Headers.Authorization;
            return Task.CompletedTask;
        });

        Assert.Equal("Bearer " + token, authorization);
        tokenService.Verify(s => s.CreateTokenAsync(It.IsAny<string>()), Times.Never);
    }
}
