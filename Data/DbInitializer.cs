using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Apply migrations automatically
        await context.Database.MigrateAsync();

        // Create roles
        string[] roles = { "Admin", "Librarian", "Reader" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create admin user
        const string adminEmail = "admin@library.com";
        const string adminPassword = "Admin123!";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "Library"
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed sample data if empty
        if (!await context.Genres.AnyAsync())
        {
            var genres = new List<Genre>
            {
                new() { Name = "Художня проза" },
                new() { Name = "Наукова фантастика" },
                new() { Name = "Детектив" },
                new() { Name = "Поезія" },
                new() { Name = "Наукова література" },
                new() { Name = "Біографія" },
                new() { Name = "Історичний роман" },
                new() { Name = "Пригодницький" }
            };
            await context.Genres.AddRangeAsync(genres);
            await context.SaveChangesAsync();
        }

        if (!await context.Authors.AnyAsync())
        {
            var authors = new List<Author>
            {
                new() { FirstName = "Тарас", LastName = "Шевченко", BirthDate = new DateTime(1814, 3, 9) },
                new() { FirstName = "Іван", LastName = "Франко", BirthDate = new DateTime(1856, 8, 27) },
                new() { FirstName = "Леся", LastName = "Українка", BirthDate = new DateTime(1871, 2, 25) },
                new() { FirstName = "Михайло", LastName = "Коцюбинський", BirthDate = new DateTime(1864, 9, 17) },
                new() { FirstName = "Ліна", LastName = "Костенко", BirthDate = new DateTime(1930, 3, 19) }
            };
            await context.Authors.AddRangeAsync(authors);
            await context.SaveChangesAsync();
        }
    }
}
