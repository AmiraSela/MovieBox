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
        var edit = await client.GetAsync($"/Movies/Edit/{movieId}");
        var delete = await client.GetAsync($"/Movies/Delete/{movieId}");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Title"] = "Unauthorized Film",
            ["Genre"] = "Dramë",
            ["Year"] = "2024",
            ["Role"] = "Admin",
            ["RoleMembership"] = "Admin",
            ["IsAdmin"] = "true"
        });

        Assert.Equal(HttpStatusCode.Redirect, edit.StatusCode);
        Assert.StartsWith("/Account/AccessDenied", edit.Headers.Location?.AbsolutePath);
        Assert.Equal(HttpStatusCode.Redirect, delete.StatusCode);
        Assert.StartsWith("/Account/AccessDenied", delete.Headers.Location?.AbsolutePath);

        var response = await client.PostAsync("/Movies/Create", form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Account/AccessDenied", response.Headers.Location?.AbsolutePath);

        var accessDenied = await client.GetAsync(response.Headers.Location);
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
