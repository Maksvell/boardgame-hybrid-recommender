using AutoMapper;
using BusinessLogicLayer.DTOs.Email;
using BusinessLogicLayer.DTOs.User;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IEmailServices;
using BusinessLogicLayer.Interfaces.IUserServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Services.UserServices;

public class AccountService(UserManager<User> userManager, IUnitOfWork<DataContext> unitOfWork,
    ITokenService tokenService, IMapper mapper, IFileStorage storage, IEmailService emailService) : IAccountService
{
    private readonly IUserRepository usersRepo = (IUserRepository)unitOfWork.GetRepository<User>();

    public async Task<UserWithTokenDto> Register(RegisterDto registerDto)
    {
        if (await UserExists(registerDto.UserName)) throw new UsernameIsTakenException(registerDto.UserName);

        var user = mapper.Map<User>(registerDto);

        var result = await userManager.CreateAsync(user, registerDto.Password);

        await userManager.AddToRoleAsync(user, "User");

        if (!result.Succeeded) throw new Exception($"{result.Errors}");

        return new UserWithTokenDto
        {
            Username = user.UserName!,
            Id = user.Id,
            Token = await tokenService.CreateTokenAsync(user),
            RefreshToken = await tokenService.GenerateRefreshTokenAsync(user)
        };
    }

    public async Task<UserWithTokenDto?> Login(LoginDto loginDto)
    {
        var user = await userManager.Users
            .FirstOrDefaultAsync(x => x.NormalizedUserName!.Equals(loginDto.UserName.ToUpper()));

        // неправильні облікові дані - очікувана ситуація, тому без винятку
        if (user == null || !await userManager.CheckPasswordAsync(user, loginDto.Password))
            return null;

        return new UserWithTokenDto
        {
            Username = user.UserName!,
            Id = user.Id,
            Token = await tokenService.CreateTokenAsync(user),
            RefreshToken = await tokenService.GenerateRefreshTokenAsync(user)
        };
    }

    public async Task Logout(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new ObjectNotFoundException(typeof(User));

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        await userManager.UpdateAsync(user);
    }

    public async Task<GetUserDto> GetAccountAsync(int id)
    {
        var user = await usersRepo.GetUserByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(User));

        var userDto = mapper.Map<GetUserDto>(user);

        if (userDto.MainPhoto is not null && userDto.MainPhoto.Url is not null)
            userDto.MainPhoto.Url = storage.GetUrl(userDto.MainPhoto.Url);

        return userDto;
    }

    public async Task<GetUserInfoDto> GetAccountInfoAsync(int id)
    {
        var user = await usersRepo.GetUserByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(User));

        var userDto = mapper.Map<GetUserInfoDto>(user);

        foreach (var photo in userDto.Photos.Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }

        return userDto;
    }

    public async Task UpdateAccountAsync(int userId, UpdateUserDto updateDto)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new ObjectNotFoundException(typeof(User));

        mapper.Map(updateDto, user);

        await userManager.UpdateAsync(user);
    }

    public async Task DeleteAccountAsync(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString()) ?? throw new ObjectNotFoundException(typeof(User));

        var photos = await usersRepo.GetAllPhotosForEntityAsync(id);

        if (photos != null)
        {
            foreach (var photo in photos.Where(p => !string.IsNullOrEmpty(p.Url)))
            {
                await storage.DeleteAsync(photo.Url!);
            }

            await usersRepo.DeleteRangePhotosAsync(photos);
        }

        await userManager.DeleteAsync(user);
    }

    public async Task SendResetPasswordEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email) ?? throw new ObjectNotFoundException(typeof(User));

        if(user.EmailConfirmed == false) throw new EmailNotConfirmedException(user);

        await userManager.UpdateSecurityStampAsync(user);

        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        //The third argument will need to be replaced with a link to the password reset page
        ResetPasswordEmailDto dto = new(user.UserName!, token, "https://www.google.com");

        await emailService.SendEmailAsync(user.Email!, dto, "ResetPasswordContent.cshtml", "Reset password");
    }

    public async Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        var user = await userManager.FindByEmailAsync(resetPasswordDto.Email) ?? throw new ObjectNotFoundException(typeof(User));

        var res = await userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword);

        await userManager.UpdateSecurityStampAsync(user);

        if(!res.Succeeded) throw new PasswordNotChangedException(res.Errors);     
    }

    public async Task SendConfirmEmailAsync(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString()) ?? throw new ObjectNotFoundException(typeof(User));

        if(user.EmailConfirmed == true) throw new EmailAlreadyConfirmedException(user);

        await userManager.UpdateSecurityStampAsync(user);

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

        //Change generation url
        var url = $"https://localhost:7038/api/account/confirm-email?email={user.Email}&token={Uri.EscapeDataString(token)}";

        ConfirmEmailViewDto dto = new(user.UserName!, url);

        await emailService.SendEmailAsync(user.Email!, dto, "ConfirmEmailContent.cshtml", "Confirm email");
    }

    public async Task ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto)
    {
        var user = await userManager.FindByEmailAsync(confirmEmailDto.Email) ?? throw new ObjectNotFoundException(typeof(User));

        var res = await userManager.ConfirmEmailAsync(user, confirmEmailDto.Token);

        await userManager.UpdateSecurityStampAsync(user);

        if(!res.Succeeded) throw new EmailConfirmationException(user);
    }

    private async Task<bool> UserExists(string username)
    {
        return await userManager.Users.AnyAsync(x => x.NormalizedUserName!.Equals(username.ToUpper()));
    }
}
