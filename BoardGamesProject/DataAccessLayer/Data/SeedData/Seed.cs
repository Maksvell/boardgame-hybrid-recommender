using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DataAccessLayer.Data.SeedData;

public static class Seed
{
    private readonly static JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    public static async Task SeedRoles(RoleManager<Role> roleManager)
    {
        if (await roleManager.Roles.AnyAsync()) return;
        var roles = new List<Role>()
        {
            new() {Name = "User", Id = 1},
            new() {Name = "Moderator", Id = 2},
            new() {Name = "Admin", Id = 3},
            new() {Name = "Worker", Id = 4}
        };

        foreach (var role in roles)
        {
            await roleManager.CreateAsync(role);
        }
    }

    public static async Task SeedUsers(UserManager<User> userManager)
    {
        if (await userManager.Users.AnyAsync()) return;

        var userData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/UserSeedData.json");

        var users = JsonSerializer.Deserialize<List<User>>(userData, options);

        if (users == null) return;

        foreach (var user in users)
        {
            await userManager.CreateAsync(user, "Pa$$w0rd");
            await userManager.AddToRoleAsync(user, "User");
        }

        var admin = new User
        {
            UserName = "admin",
            Fullname = "admin",
            Description = "",
            Interests = ""
        };

        await userManager.CreateAsync(admin, "Pa$$w0rd");
        await userManager.AddToRolesAsync(admin, ["Admin"]);
    }

    public static async Task SeedData(DataContext context)
    {
        //if (await context.Products.AnyAsync()) return;
        
        var productTypeData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/ProductTypeSeedData.json");
        var themeData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/ThemeSeedData.json");
        var genreData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/GenreSeedData.json");
        var categoryData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/CategorySeedData.json");
        var productData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/ProductSeedData.json");
        var gameInfoData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/GameInfoSeedData.json");
        var themeProductData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/ThemeProductSeedData.json");
        var categoryGameData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/CategoryGameSeedData.json");
        var genreGameData = await File.ReadAllTextAsync("../DataAccessLayer/Data/SeedData/GenreGameSeedData.json");

        var productTypes = JsonSerializer.Deserialize<List<ProductType>>(productTypeData, options);
        var themes = JsonSerializer.Deserialize<List<Theme>>(themeData, options);
        var genres = JsonSerializer.Deserialize<List<Genre>>(genreData, options);
        var categories = JsonSerializer.Deserialize<List<Category>>(categoryData, options);
        var products = JsonSerializer.Deserialize<List<Product>>(productData, options);
        var gameInfos = JsonSerializer.Deserialize<List<GameInfo>>(gameInfoData, options);
        var themeProducts = JsonSerializer.Deserialize<List<ThemeProduct>>(themeProductData, options);
        var genreGames = JsonSerializer.Deserialize<List<GenreGame>>(genreGameData, options);
        var categoryGames = JsonSerializer.Deserialize<List<CategoryGame>>(categoryGameData, options);

        if (!await context.ProductTypes.AnyAsync()) await context.ProductTypes.AddRangeAsync(productTypes!);
        if (!await context.Themes.AnyAsync()) await context.Themes.AddRangeAsync(themes!);
        if (!await context.Genres.AnyAsync()) await context.Genres.AddRangeAsync(genres!);
        if (!await context.Category.AnyAsync()) await context.Category.AddRangeAsync(categories!);
        await context.SaveChangesAsync();

        if (!await context.Products.AnyAsync()) await context.Products.AddRangeAsync(products!);
        await context.SaveChangesAsync();

        if (!await context.GameInfos.AnyAsync()) await context.GameInfos.AddRangeAsync(gameInfos!);
        if (!await context.ThemeProducts.AnyAsync()) await context.ThemeProducts.AddRangeAsync(themeProducts!);
        await context.SaveChangesAsync();

        if (!await context.GenreGames.AnyAsync()) await context.GenreGames.AddRangeAsync(genreGames!);
        if (!await context.CategoryGames.AnyAsync()) await context.CategoryGames.AddRangeAsync(categoryGames!);
        await context.SaveChangesAsync();
    }
}
