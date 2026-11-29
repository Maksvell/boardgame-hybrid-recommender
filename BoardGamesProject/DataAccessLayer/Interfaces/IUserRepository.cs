using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;

namespace DataAccessLayer.Interfaces;

public interface IUserRepository : IRepository<User>, IWithPhotoRepository<UserPhoto>
{
    Task<PagedList<User>> GetPaginatedUsersWithRolesAsync(UserParams userParams);
    Task<PagedList<User>> GetPaginatedUsersAsync(UserParams UserParams);
    Task<User?> GetUserWithRolesByIdAsync(int id);
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<bool> IsUserExistAsync(int id);
}