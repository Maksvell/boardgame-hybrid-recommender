using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace DataAccessLayer.Entities;

public class User : IdentityUser<int>
{
    public string? Fullname { get; set; }
    public string? Description { get; set; }
    public string? Interests { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public List<UserPhoto> Photos { get; set; } = [];
    public List<History> Histories { get; set; } = [];
    public List<Review> Reviews { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
    public List<Reaction> Reactions { get; set; } = [];
    public List<ProductView> ProductViews { get; set; } = [];
}