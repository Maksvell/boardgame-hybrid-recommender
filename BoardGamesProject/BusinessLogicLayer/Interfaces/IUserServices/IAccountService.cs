using BusinessLogicLayer.DTOs.User;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Interfaces.IUserServices;

public interface IAccountService
{
    Task<UserWithTokenDto> Register(RegisterDto registerDto);
    /// <summary>Повертає токени користувача або null, якщо ім'я чи пароль неправильні.</summary>
    Task<UserWithTokenDto?> Login(LoginDto loginDto);
    Task Logout(int userId);
    Task<GetUserDto> GetAccountAsync(int id);
    Task<GetUserInfoDto> GetAccountInfoAsync(int id);
    Task UpdateAccountAsync(int userId, UpdateUserDto updateDto);
    Task DeleteAccountAsync(int id);
    Task SendResetPasswordEmailAsync(string email);
    Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task SendConfirmEmailAsync(int id);
    Task ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto);
}