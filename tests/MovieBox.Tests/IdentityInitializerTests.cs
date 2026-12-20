using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Data;
using MovieBox.Models;
using Xunit;

namespace MovieBox.Tests;

public class IdentityInitializerTests
{
    [Fact]
    public async Task CreatesRolesAndConfiguredAdminIdempotently()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        using var provider = CreateProvider(connection);
        await MigrateAsync(provider);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BootstrapAdmin:Email"] = "admin@example.test",
                ["BootstrapAdmin:Password"] = "Secure-test-Admin-2026!"
            })
            .Build();

        await IdentityInitializer.InitializeAsync(provider, configuration);
        await IdentityInitializer.InitializeAsync(provider, configuration);

        using var scope = provider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = await roleManager.Roles.Select(role => role.Name).OrderBy(name => name).ToListAsync();
        var admin = await userManager.FindByEmailAsync("admin@example.test");

        Assert.Equal(new[] { "Admin", "User" }, roles);
        Assert.NotNull(admin);
        Assert.True(await userManager.CheckPasswordAsync(admin, "Secure-test-Admin-2026!"));
        Assert.NotEqual("Secure-test-Admin-2026!", admin.PasswordHash);
        Assert.True(await userManager.IsInRoleAsync(admin, "Admin"));
        Assert.False(await userManager.IsInRoleAsync(admin, "User"));
    }

    [Fact]
    public async Task CreatesRolesWithoutAnAdminWhenBootstrapIsNotConfigured()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        using var provider = CreateProvider(connection);
        await MigrateAsync(provider);
        var configuration = new ConfigurationBuilder().Build();

        await IdentityInitializer.InitializeAsync(provider, configuration);

        using var scope = provider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        Assert.True(await roleManager.RoleExistsAsync("Admin"));
        Assert.True(await roleManager.RoleExistsAsync("User"));
        Assert.Empty(await userManager.Users.ToListAsync());
    }

    [Fact]
    public async Task RejectsPartialAdminBootstrapConfiguration()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        using var provider = CreateProvider(connection);
        await MigrateAsync(provider);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BootstrapAdmin:Email"] = "admin@example.test"
            })
            .Build();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => IdentityInitializer.InitializeAsync(provider, configuration));
    }

    private static ServiceProvider CreateProvider(SqliteConnection connection)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<MovieBoxContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MovieBoxContext>();

        return services.BuildServiceProvider();
    }

    private static async Task MigrateAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
        await context.Database.MigrateAsync();
    }
}
