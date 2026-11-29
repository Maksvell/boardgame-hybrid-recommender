using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Data;

public class DataContext(DbContextOptions options)
    : IdentityDbContext<User, Role, int, IdentityUserClaim<int>,
       UserRole, IdentityUserLogin<int>, IdentityRoleClaim<int>,
       IdentityUserToken<int>>(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<GameInfo> GameInfos { get; set; }
    public DbSet<GameFiles> GameFiles { get; set; }
    public DbSet<ProductPhoto> ProductPhotos { get; set; }
    public DbSet<ProductType> ProductTypes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<ProductOrder> ProductOrders { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<ReviewPhoto> ReviewPhotos { get; set; }
    public DbSet<Reaction> Reactions { get; set; }
    public DbSet<History> History { get; set; }
    public DbSet<Theme> Themes { get; set; }
    public DbSet<ThemeProduct> ThemeProducts { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<GenreGame> GenreGames { get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<CategoryGame> CategoryGames { get; set; }
    public DbSet<Mechanic> Mechanics { get; set; }
    public DbSet<MechanicGame> MechanicGames { get; set; }
    public DbSet<ProductView> ProductViews { get; set; }
    public DbSet<UserPhoto> UserPhotos { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Role>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Product>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<GameInfo>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<GameFiles>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ProductPhoto>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ProductType>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ProductOrder>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Order>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Review>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ReviewPhoto>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Theme>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ThemeProduct>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ProductPhoto>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Genre>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<GenreGame>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Category>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<CategoryGame>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<UserPhoto>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<History>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<Mechanic>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<MechanicGame>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
        builder.Entity<ProductView>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Entity<User>()
            .HasMany(u => u.UserRoles)
            .WithOne(ur => ur.User)
            .HasForeignKey(ur => ur.UserId)
            .IsRequired();
        builder.Entity<User>()
            .HasIndex(t => t.UserName)
            .IsUnique();
        builder.Entity<User>()
            .HasIndex(t => t.Email)
            .IsUnique();

        builder.Entity<Role>()
            .HasMany(u => u.UserRoles)
            .WithOne(ur => ur.Role)
            .HasForeignKey(ur => ur.RoleId)
            .IsRequired();

        builder.Entity<History>()
            .HasOne(h => h.Product)
            .WithMany(p => p.Histories)
            .HasForeignKey(h => h.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<GenreGame>()
            .HasOne(gp => gp.Genre)
            .WithMany(g => g.GenreGames)
            .HasForeignKey(gp => gp.GenreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<GenreGame>()
            .HasOne(gp => gp.GameInfo)
            .WithMany(p => p.GenreGames)
            .HasForeignKey(gp => gp.GameInfoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductOrder>()
            .HasOne(po => po.Order)
            .WithMany(o => o.ProductOrders)
            .HasForeignKey(po => po.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductOrder>()
            .HasOne(po => po.Product)
            .WithMany(p => p.ProductOrders)
            .HasForeignKey(po => po.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Review>()
            .HasOne(r => r.Product)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductPhoto>()
            .HasOne(pp => pp.Product)
            .WithMany(p => p.ProductPhotos)
            .HasForeignKey(pp => pp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserPhoto>()
            .HasOne(up => up.User)
            .WithMany(u => u.Photos)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ReviewPhoto>()
            .HasOne(rp => rp.Review)
            .WithMany(r => r.ReviewPhotos)
            .HasForeignKey(rp => rp.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Product>()
            .HasOne(p => p.GameInfo)
            .WithOne(g => g.Product)
            .HasForeignKey<GameInfo>(g => g.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Product>()
            .HasOne(p => p.ProductType)
            .WithMany(pt => pt.Products)
            .HasForeignKey(p => p.ProductTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Product>()
            .HasMany(p => p.ThemeProducts)
            .WithOne(tp => tp.Product)
            .HasForeignKey(tp => tp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Theme>()
            .HasMany(t => t.ThemeProducts)
            .WithOne(tp => tp.Theme)
            .HasForeignKey(tp => tp.ThemeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CategoryGame>()
            .HasOne(gp => gp.Category)
            .WithMany(g => g.CategoryGames)
            .HasForeignKey(gp => gp.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CategoryGame>()
            .HasOne(gp => gp.GameInfo)
            .WithMany(p => p.CategoryGames)
            .HasForeignKey(gp => gp.GameInfoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<GameFiles>()
            .HasOne(p => p.GameInfo)
            .WithMany(g => g.GameFiles)
            .HasForeignKey(g => g.GameInfoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MechanicGame>()
            .HasOne(mg => mg.Mechanic)
            .WithMany(m => m.MechanicGames)
            .HasForeignKey(mg => mg.MechanicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MechanicGame>()
            .HasOne(mg => mg.GameInfo)
            .WithMany(g => g.MechanicGames)
            .HasForeignKey(mg => mg.GameInfoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Mechanic>()
            .HasIndex(m => m.Name)
            .IsUnique();

        builder.Entity<ProductView>()
            .HasOne(v => v.User)
            .WithMany(u => u.ProductViews)
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductView>()
            .HasOne(v => v.Product)
            .WithMany(p => p.ProductViews)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductView>()
            .HasIndex(v => new { v.UserId, v.ViewedAt });

        builder.Entity<Product>()
            .HasIndex(p => p.BggId)
            .IsUnique();
    }
}