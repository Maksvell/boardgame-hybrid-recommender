using BusinessLogicLayer.DTOs.User;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Extensions;
using BusinessLogicLayer.Interfaces.IUserServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoardGamesProject.WebAPI.Controllers;

public class AccountController(IAccountService accountService, IUserPhotoService userPhotoService) : BaseApiController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var user = await accountService.Register(registerDto);

        Response.Cookies.Append("AuthToken", user.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        Response.Cookies.Append("RefreshToken", user.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        return Ok(new { user.Username, user!.Id});
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await accountService.Login(loginDto);

        if (user == null)
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Detail = "Invalid username or password"
            });

        Response.Cookies.Append("AuthToken", user.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        Response.Cookies.Append("RefreshToken", user.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        return Ok(new { user.Username, user.Id });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        accountService.Logout(User.GetUserId());

        Response.Cookies.Delete("AuthToken");
        Response.Cookies.Delete("RefreshToken");

        return Ok();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAccount()
    {
        var user = await accountService.GetAccountInfoAsync(User.GetUserId());

        return Ok(user);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> UpdateAccount(UpdateUserDto updateDto)
    {
        await accountService.UpdateAccountAsync(User.GetUserId(), updateDto);

        return Ok();
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteAccount()
    {
        await accountService.DeleteAccountAsync(User.GetUserId());
        
        return Ok();
    }

    [HttpGet("reset-password/email")]
    public async Task<IActionResult> SendResetPasswordEmail(string email)
    {
        await accountService.SendResetPasswordEmailAsync(email);

        return Ok();
    }

    [HttpPut("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        await accountService.ResetPasswordAsync(resetPasswordDto);

        return Ok();
    }

    [Authorize]
    [HttpGet("confirm-email/email")]
    public async Task<IActionResult> SendConfirmEmail()
    {
        await accountService.SendConfirmEmailAsync(User.GetUserId());

        return Ok();
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDto confirmEmailDto)
    {
        try
        {
            await accountService.ConfirmEmailAsync(confirmEmailDto);
        }
        catch
        {
            //Change generation url "Confirmation fail page"
            return Redirect("https://refactoring.guru");
        }

        //Change generation url "Index page"
        return Redirect("https://refactoring.guru/uk/design-patterns/singleton");
    }

    #region *** UserPhoto methods ***

    [Authorize]
    [HttpPost("photo")]
    public async Task<IActionResult> AddPhoto(IFormFile file)
    {
        await userPhotoService.AddPhotoAsync(User.GetUserId(), file);

        return Ok();
    }

    [Authorize]
    [HttpPut("set-main-photo/{id:int}")]
    public async Task<IActionResult> SetMainPhoto(int id)
    {
        await userPhotoService.SetMainPhotoByIdAsync(User.GetUserId(), id);

        return Ok();
    }

    [Authorize]
    [HttpDelete("photo/{id:int}")]
    public async Task<IActionResult> DeletePhoto(int id)
    {
        await userPhotoService.DeletePhotoByIdAsync(User.GetUserId(), id);

        return Ok();
    }

    #endregion
}
