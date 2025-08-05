using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Web.Auth.Demo.Data;
using Web.Auth.Demo.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        var admin = new User
        {
            Email = "admin@example.com",
            PasswordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("123456")))
        };
        var user = new User
        {
            Email = "user@example.com",
            PasswordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("123456")))
        };

        var roleAdmin = new Role { Name = "Admin" };
        var roleUser = new Role { Name = "User" };

        db.Users.AddRange(admin, user);
        db.Roles.AddRange(roleAdmin, roleUser);
        db.SaveChanges();

        db.UserRoles.AddRange(
            new UserRole { UserId = admin.Id, RoleId = roleAdmin.Id },
            new UserRole { UserId = user.Id, RoleId = roleUser.Id }
        );

        db.SaveChanges();
    }
}

app.Run();