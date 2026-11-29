using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using BusinessLogicLayer.DTOs.User;
using DataAccessLayer.Storage;
using BusinessLogicLayer.Interfaces.IUserServices;
using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer.Services.UserServices;

public class UserService(IUnitOfWork<DataContext> unitOfWork, UserManager<User> userManager,
    IMapper mapper, IFileStorage storage) : IUserService
{
    private readonly IUserRepository usersRepo = (IUserRepository)unitOfWork.GetRepository<User>();

    public async Task<PagedList<UserWithRolesDto>> GetPaginatedUsersWtihRolesAsync(UserParams userParams)
    {
        var users = await usersRepo.GetPaginatedUsersWithRolesAsync(userParams);

        var usersDto = mapper.Map<PagedList<UserWithRolesDto>>(users);

        foreach (var user in usersDto.Where(user =>
            !string.IsNullOrEmpty(user.MainPhoto?.Url)))
        {
            user.MainPhoto!.Url = storage.GetUrl(user.MainPhoto.Url);
        }

        return usersDto;
    }

    public async Task<UserWithRolesDto> GetUserWithRolesByIdAsync(int id)
    {
        var user = await usersRepo.GetUserWithRolesByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(User));

        var userDto = mapper.Map<UserWithRolesDto>(user);

        if (!string.IsNullOrEmpty(userDto.MainPhoto?.Url))
            userDto.MainPhoto.Url = storage.GetUrl(userDto.MainPhoto.Url);

        return userDto;
    }

    public async Task<PagedList<GetUserDto>> GetPaginatedUsersAsync(UserParams userParams)
    {
        var users = await usersRepo.GetPaginatedUsersAsync(userParams);

        var usersDto = mapper.Map<PagedList<GetUserDto>>(users);

        foreach (var user in usersDto.Where(u => !string.IsNullOrEmpty(u.MainPhoto?.Url)))
        {
            user.MainPhoto!.Url = storage.GetUrl(user.MainPhoto.Url);
        }

        return usersDto;
    }

    public async Task<GetUserInfoDto> GetUserByIdAsync(int id)
    {
        var user = await usersRepo.GetUserByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(User));

        var userDto = mapper.Map<GetUserInfoDto>(user);

        foreach (var photo in userDto.Photos.Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            photo.Url = storage.GetUrl(photo.Url);
        }

        return userDto;
    }

    public async Task<UserWithRolesDto> GetUserWithRolesByUsernameAsync(string username)
    {
        var user = await usersRepo.GetUserByUsernameAsync(username) ?? throw new ObjectNotFoundException(typeof(User));

        var userDto = mapper.Map<UserWithRolesDto>(user);

        if (!string.IsNullOrEmpty(userDto.MainPhoto?.Url))
            userDto.MainPhoto.Url = storage.GetUrl(userDto.MainPhoto.Url);

        return userDto;
    }

    public async Task UpdateUserRoleAsync(int id, UpdateUserRoleDto roleUpdateDto)
    {
        var user = await userManager.FindByIdAsync(id.ToString()) ?? throw new ObjectNotFoundException(typeof(User));

        var userRoles = await userManager.GetRolesAsync(user);

        if (userRoles.Contains(roleUpdateDto.Role.ToString()))
        {
            await userManager.RemoveFromRoleAsync(user, roleUpdateDto.Role.ToString());
        }
        else
        {
            await userManager.AddToRoleAsync(user, roleUpdateDto.Role.ToString());
        }
    }

    public async Task DeleteUserAsync(int id)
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
}