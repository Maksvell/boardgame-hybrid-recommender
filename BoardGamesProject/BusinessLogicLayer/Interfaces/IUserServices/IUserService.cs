using BusinessLogicLayer.DTOs.User;
using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.Interfaces.IUserServices;

public interface IUserService
{
    Task<PagedList<UserWithRolesDto>> GetPaginatedUsersWtihRolesAsync(UserParams userParams);
    Task<GetUserInfoDto> GetUserByIdAsync(int id);
    Task<UserWithRolesDto> GetUserWithRolesByIdAsync(int id);
    Task<UserWithRolesDto> GetUserWithRolesByUsernameAsync(string username);
    Task<PagedList<GetUserDto>> GetPaginatedUsersAsync(UserParams userParams);
    Task UpdateUserRoleAsync(int id, UpdateUserRoleDto roleUpdateDto);
    Task DeleteUserAsync(int id);
}
