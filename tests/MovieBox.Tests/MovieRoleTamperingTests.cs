using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Models;
using System.Net;
using Xunit;

namespace MovieBox.Tests;

public class MovieRoleTamperingTests
{
    [Fact]
    public async Task UserCannotPromoteThemselvesOrChangeMoviesWithSubmittedAdminRole()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var user = new ApplicationUser
        {
            Email = "user@example.test",
            EmailConfirmed = true,
            UserName = "user@example.test"
        };
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var createResult = await userManager.CreateAsync(user, "Testing-password-2026!");
            Assert.True(createResult.Succeeded);
            var roleResult = await userManager.AddToRoleAsync(user, "User");
            Assert.True(roleResult.Succeeded);
        }

        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, "User");
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.UserIdHeader, user.Id);
        var before = await MovieTestData.GetSnapshotAsync(factory);
        var movieId = before.First().Id;
        var paths = new[] { "/Movies/Create", $"/Movies/Edit/{movieId}", $"/Movies/Delete/{movieId}" };
        foreach (var path in paths)
        {
            var getResponse = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, getResponse.StatusCode);
            Assert.StartsWith("/Account/AccessDenied", getResponse.Headers.Location?.AbsolutePath);

            using var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Id"] = movieId.ToString(),
                ["Title"] = "Unauthorized Film",
                ["Genre"] = "Dramë",
                ["Year"] = "2024",
                ["Role"] = "Admin",
                ["RoleMembership"] = "Admin",
                ["IsAdmin"] = "true"
            });
            var postResponse = await client.PostAsync(path, form);
            Assert.Equal(HttpStatusCode.Redirect, postResponse.StatusCode);
            Assert.StartsWith("/Account/AccessDenied", postResponse.Headers.Location?.AbsolutePath);
        }

        var accessDenied = await client.GetAsync("/Account/AccessDenied");
        var message = await accessDenied.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, accessDenied.StatusCode);
        Assert.Contains("Nuk keni leje për këtë veprim.", message);

        var after = await MovieTestData.GetSnapshotAsync(factory);
        Assert.Equal(before, after);
        Assert.Equal(movieId, after[0].Id);
        using var verificationScope = factory.Services.CreateScope();
        var verificationUserManager = verificationScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var currentUser = await verificationUserManager.FindByIdAsync(user.Id);
        Assert.NotNull(currentUser);
        Assert.Equal(new[] { "User" }, await verificationUserManager.GetRolesAsync(currentUser));
    }
}
