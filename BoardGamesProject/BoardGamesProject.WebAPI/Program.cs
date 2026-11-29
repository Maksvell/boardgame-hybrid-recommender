using BoardGamesProject.WebAPI.Extensions;
using BoardGamesProject.WebAPI.Middlewares;
using DataAccessLayer.Data;
using DataAccessLayer.Data.SeedData;
using DataAccessLayer.Entities;
using DataAccessLayer.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddLocalFileStorage(builder.Configuration, builder.Environment.ContentRootPath);

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Host.UseCustomSerilog();

var app = builder.Build();

app.UseCors(x => x
    .WithOrigins("http://localhost:5173", "https://localhost:5173")
    .AllowAnyHeader().AllowAnyMethod().AllowCredentials());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Uploaded files (photos, game files) are stored on local disk and served as static files
var fileStorageOptions = app.Services.GetRequiredService<FileStorageOptions>();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        app.Services.GetRequiredService<LocalFileStorage>().RootFullPath),
    RequestPath = "/" + fileStorageOptions.RequestPath.Trim('/'),
    ServeUnknownFileTypes = true
});

app.UseMiddleware<JwtCookieMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
try
{
    var context = services.GetRequiredService<DataContext>();
    var userManager = services.GetRequiredService<UserManager<User>>();
    var roleManager = services.GetRequiredService<RoleManager<Role>>();
    await context.Database.MigrateAsync();
    await Seed.SeedData(context);
    await Seed.SeedRoles(roleManager);
    await Seed.SeedUsers(userManager);
}
catch (Exception exception)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(exception, "An error occured during migrations");
}

app.Run();
