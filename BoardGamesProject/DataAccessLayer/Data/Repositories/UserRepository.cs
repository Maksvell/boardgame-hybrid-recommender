using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data.Repositories;

public class UserRepository(UserManager<User> userManager, DataContext context) 
    : Repository<User>(context), IUserRepository
{
    public async Task<PagedList<User>> GetPaginatedUsersWithRolesAsync(UserParams userParams)
    {
        var query = userManager.Users
            .OrderBy(x => x.UserName)
            .Include(x => x.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Include(x => x.Photos)
            .AsQueryable();

        if (!string.IsNullOrEmpty(userParams.Search))
        {
            query = query.Where(p => EF.Functions.Like(p.UserName!.ToLower(), $"%{userParams.Search.ToLower()}%"));
        }

        await query.ForEachAsync(u => u.Photos = u.Photos.Where(ph => ph.IsMain).ToList());

        return await PagedList<User>.CreateAsync(query, userParams.PageNumber, userParams.PageSize);
    }

    public async Task<PagedList<User>> GetPaginatedUsersAsync(UserParams userParams)
    {
        var query = userManager.Users
            .OrderBy(x => x.UserName)
            .Include(x => x.Photos)
            .AsQueryable();

        if (!string.IsNullOrEmpty(userParams.Search))
        {
            query = query.Where(p => EF.Functions.Like(p.UserName!.ToLower(), $"%{userParams.Search.ToLower()}%"));
        }

        await query.ForEachAsync(u => u.Photos = u.Photos.Where(ph => ph.IsMain).ToList());

        return await PagedList<User>.CreateAsync(query, userParams.PageNumber, userParams.PageSize);
    }

    public Task<User?> GetUserWithRolesByIdAsync(int id)
    {
        return userManager.Users
            .Where(x => x.Id == id)
            .Include(x => x.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Include(x => x.Photos)
            .FirstOrDefaultAsync();
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        return userManager.Users
            .Where(x => x.Id == id)
            .Include(x => x.Photos)
            .Include(x => x.UserRoles)
                .ThenInclude (ur => ur.Role)
            .FirstOrDefaultAsync();
    }

    public Task<User?> GetUserByUsernameAsync(string username)
    {
        return userManager.Users
            .Where(x => x.NormalizedUserName!.Equals(username.ToUpper()))
            .Include(x => x.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Include(x => x.Photos)
            .FirstOrDefaultAsync();
    }

    public Task<bool> IsUserExistAsync(int id)
    {
        return userManager.Users.AnyAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<UserPhoto>?> GetAllPhotosForEntityAsync(int entityId)
    {
        return await context.UserPhotos
            .Where(x => x.UserId == entityId)
            .ToListAsync();
    }

    public Task<UserPhoto?> GetPhotoForEntityByIdAsync(int userId, int photoId)
    {
        return context.UserPhotos
            .FirstOrDefaultAsync(p => p.Id == photoId && p.UserId == userId);
    }

    public async Task AddRangePhotosAsync(IEnumerable<UserPhoto> photos)
    {
        await context.UserPhotos.AddRangeAsync(photos);
        await context.SaveChangesAsync();
    }

    public async Task DeleteRangePhotosAsync(IEnumerable<UserPhoto> photos)
    {
        context.UserPhotos.RemoveRange(photos);
        await context.SaveChangesAsync();
    }

    public Task<bool> EntityHasPhotosAsync(int id)
    {
        return userManager.Users
            .AnyAsync(u => u.Id == id && u.Photos.Count != 0);
    }
}