using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Models;

namespace MovieBox.Data;

public static class IdentityInitializer
{
    private const string AdminRole = "Admin";
    private const string UserRole = "User";

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var adminEmail = configuration["BootstrapAdmin:Email"];
        var adminPassword = configuration["BootstrapAdmin:Password"];
        var hasAdminEmail = !string.IsNullOrWhiteSpace(adminEmail);
        var hasAdminPassword = !string.IsNullOrWhiteSpace(adminPassword);

        if (hasAdminEmail != hasAdminPassword)
        {
            throw new InvalidOperationException("Duhet të konfiguroni emailin dhe fjalëkalimin e administratorit së bashku.");
        }

        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                EnsureSucceeded(result);
            }
        }

        if (!hasAdminEmail)
        {
            return;
        }

        var admin = await userManager.FindByEmailAsync(adminEmail!);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Email = adminEmail,
                EmailConfirmed = true,
                UserName = adminEmail
            };

            var createResult = await userManager.CreateAsync(admin, adminPassword!);
            EnsureSucceeded(createResult);
        }

        var existingRoles = await userManager.GetRolesAsync(admin);
        if (existingRoles.Count != 1 || !existingRoles.Contains(AdminRole, StringComparer.Ordinal))
        {
            if (existingRoles.Count > 0)
            {
                EnsureSucceeded(await userManager.RemoveFromRolesAsync(admin, existingRoles));
            }

            EnsureSucceeded(await userManager.AddToRoleAsync(admin, AdminRole));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errorCodes = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new InvalidOperationException($"Nuk mund të inicializohet Identity: {errorCodes}");
        }
    }
}
