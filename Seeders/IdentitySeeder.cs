using BarberApi.Models;
using Microsoft.AspNetCore.Identity;

namespace BarberApi.Seeders;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["User", "Admin", "SuperAdmin"];

    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo crear el rol {role}: " +
                        string.Join(" ", roleResult.Errors.Select(error => error.Description)));
                }
            }
        }

        var email = configuration["Seed:Email"]?.Trim();
        var password = configuration["Seed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Seed:Email y Seed:Password deben estar configurados.");
        }

        var superAdmin = await userManager.FindByEmailAsync(email);
        if (superAdmin is null)
        {
            superAdmin = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(superAdmin, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "No se pudo crear el superadministrador: " +
                    string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(superAdmin, "SuperAdmin"))
        {
            var roleResult = await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "No se pudo asignar el rol SuperAdmin: " +
                    string.Join(" ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }
}
