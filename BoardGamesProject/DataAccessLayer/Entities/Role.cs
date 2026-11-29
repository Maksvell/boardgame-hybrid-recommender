using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Entities;

public class Role : IdentityRole<int>
{
    public ICollection<UserRole> UserRoles { get; set; } = [];
}

