using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace InventoryStorage.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IConfiguration configuration)
    {
        await SeedRoleAsync(roleManager, AppRoles.Admin);
        await SeedRoleAsync(roleManager, AppRoles.Staff);

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var adminFullName = configuration["SeedAdmin:FullName"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword) ||
            string.IsNullOrWhiteSpace(adminFullName))
        {
            return;
        }

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

        if (existingAdmin is not null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = adminFullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to seed admin user: {errors}");
        }

        await userManager.AddToRoleAsync(admin, AppRoles.Admin);
    }

    private static async Task SeedRoleAsync(
        RoleManager<IdentityRole<Guid>> roleManager,
        string roleName)
    {
        var exists = await roleManager.RoleExistsAsync(roleName);

        if (exists)
        {
            return;
        }

        await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
    }
}