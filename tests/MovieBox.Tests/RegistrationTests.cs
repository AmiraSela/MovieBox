using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Models;
using Xunit;

namespace MovieBox.Tests;

public class RegistrationTests
{
    [Fact]
    public async Task PublicRegistrationAssignsOnlyUserEvenWhenAdminRoleIsSubmitted()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var registerPage = await client.GetStringAsync("/Account/Register");
        var token = MovieTestData.GetAntiforgeryToken(registerPage);

        Assert.DoesNotContain("name=\"Role\"", registerPage);
        Assert.DoesNotContain("name=\"RoleMembership\"", registerPage);
        Assert.Contains("Fjalëkalimi duhet të ketë të paktën 12 karaktere.", WebUtility.HtmlDecode(registerPage));

        var response = await client.PostAsync(
            "/Account/Register",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Email"] = "student@example.test",
                ["Password"] = "Secure-test-User-2026!",
                ["ConfirmPassword"] = "Secure-test-User-2026!",
                ["Role"] = "Admin",
                ["RoleMembership"] = "Admin"
            }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.ToString());

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync("student@example.test");
        Assert.NotNull(user);
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(user));
    }

    [Fact]
    public async Task DuplicateEmailIsRejectedWithAlbanianMessage()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var registerPage = await client.GetStringAsync("/Account/Register");
        var token = MovieTestData.GetAntiforgeryToken(registerPage);
        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "duplicate@example.test",
            ["Password"] = "Secure-test-User-2026!",
            ["ConfirmPassword"] = "Secure-test-User-2026!"
        };

        var firstResponse = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, firstResponse.StatusCode);

        var duplicateResponse = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));
        var html = WebUtility.HtmlDecode(await duplicateResponse.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, duplicateResponse.StatusCode);
        Assert.Contains("Ky email është përdorur tashmë.", html);
    }

    [Fact]
    public async Task InvalidRegistrationInputsShowAlbanianValidation()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var registerPage = await client.GetStringAsync("/Account/Register");
        var token = MovieTestData.GetAntiforgeryToken(registerPage);

        var response = await client.PostAsync(
            "/Account/Register",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Email"] = "not-an-email",
                ["Password"] = "short",
                ["ConfirmPassword"] = "different"
            }));
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Emaili nuk është i vlefshëm.", html);
        Assert.Contains("Fjalëkalimi duhet të ketë të paktën 12 karaktere.", html);
        Assert.Contains("Fjalëkalimet nuk përputhen.", html);
    }
}
