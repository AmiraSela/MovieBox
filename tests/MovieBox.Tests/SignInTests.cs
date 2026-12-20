using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Models;
using Xunit;

namespace MovieBox.Tests;

public class SignInTests
{
    [Fact]
    public async Task LoginCreatesAnAuthenticatedSessionAndLogoutEndsIt()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var (user, password) = await CreateUserAsync(factory, "signin@example.test");
        var loginPage = await client.GetStringAsync("/Account/Login");
        var loginToken = MovieTestData.GetAntiforgeryToken(loginPage);

        var loginResponse = await client.PostAsync(
            "/Account/Login",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = loginToken,
                ["Email"] = user.Email!,
                ["Password"] = password
            }));

        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);
        var restrictedResponse = await client.GetAsync("/Movies/Create");
        Assert.Equal(HttpStatusCode.Redirect, restrictedResponse.StatusCode);
        Assert.StartsWith("/Account/AccessDenied", restrictedResponse.Headers.Location?.AbsolutePath);

        var home = await client.GetStringAsync("/");
        Assert.Contains("Dil nga llogaria", home);
        var logoutToken = MovieTestData.GetAntiforgeryToken(home);
        var logoutResponse = await client.PostAsync(
            "/Account/Logout",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = logoutToken
            }));

        Assert.Equal(HttpStatusCode.Redirect, logoutResponse.StatusCode);
        var signedOutResponse = await client.GetAsync("/Movies/Create");
        Assert.Equal(HttpStatusCode.Redirect, signedOutResponse.StatusCode);
        Assert.StartsWith("/Account/Login", signedOutResponse.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task UnknownEmailWrongPasswordAndLockoutUseTheSameGenericMessage()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var (user, password) = await CreateUserAsync(factory, "lockout@example.test");
        var loginPage = await client.GetStringAsync("/Account/Login");
        var token = MovieTestData.GetAntiforgeryToken(loginPage);

        var unknownEmail = await PostLoginAsync(client, token, "missing@example.test", password);
        var wrongPassword = await PostLoginAsync(client, token, user.Email!, "incorrect-password");
        var genericMessage = "Emaili ose fjalëkalimi është i pasaktë.";

        Assert.Contains(genericMessage, unknownEmail);
        Assert.Contains(genericMessage, wrongPassword);

        string lockedOutResponse = string.Empty;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            lockedOutResponse = await PostLoginAsync(client, token, user.Email!, "incorrect-password");
        }

        Assert.Contains(genericMessage, lockedOutResponse);
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var currentUser = await userManager.FindByIdAsync(user.Id);
        Assert.NotNull(currentUser);
        Assert.True(await userManager.IsLockedOutAsync(currentUser));
    }

    private static async Task<(ApplicationUser User, string Password)> CreateUserAsync(
        MovieBoxApplicationFactory factory,
        string email)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            Email = email,
            EmailConfirmed = true,
            UserName = email
        };
        const string password = "Secure-test-User-2026!";
        var createResult = await userManager.CreateAsync(user, password);
        Assert.True(createResult.Succeeded);
        var roleResult = await userManager.AddToRoleAsync(user, "User");
        Assert.True(roleResult.Succeeded);
        return (user, password);
    }

    private static async Task<string> PostLoginAsync(
        HttpClient client,
        string token,
        string email,
        string password)
    {
        var response = await client.PostAsync(
            "/Account/Login",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Email"] = email,
                ["Password"] = password
            }));
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
