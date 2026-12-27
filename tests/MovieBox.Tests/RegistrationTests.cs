using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Data;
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
        Assert.Single(Regex.Matches(html, Regex.Escape("Ky email është përdorur tashmë.")));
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
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
        Assert.Equal(0, await database.Users.CountAsync());
    }

    [Fact]
    public async Task RepeatedRegistrationKeepsOriginalPasswordAndRole()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var registerPage = await client.GetStringAsync("/Account/Register");
        var moviesBefore = await MovieTestData.GetSnapshotAsync(factory);
        var registerToken = MovieTestData.GetAntiforgeryToken(registerPage);
        var firstResponse = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(registerToken, "Student@example.test", "Original-password-2026!")));
        var repeatedResponse = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(registerToken, "student@EXAMPLE.test", "Different-password-2026!")));

        Assert.Equal(HttpStatusCode.Redirect, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, repeatedResponse.StatusCode);
        Assert.Single(Regex.Matches(
            WebUtility.HtmlDecode(await repeatedResponse.Content.ReadAsStringAsync()),
            Regex.Escape("Ky email është përdorur tashmë.")));

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync("STUDENT@example.test");
        Assert.NotNull(user);
        Assert.True(await userManager.CheckPasswordAsync(user, "Original-password-2026!"));
        Assert.False(await userManager.CheckPasswordAsync(user, "Different-password-2026!"));
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(user));
        var database = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
        Assert.Equal(1, await database.Users.CountAsync());
        Assert.Equal(moviesBefore, await MovieTestData.GetSnapshotAsync(factory));

        var loginPage = await client.GetStringAsync("/Account/Login");
        var loginToken = MovieTestData.GetAntiforgeryToken(loginPage);
        var wrongPasswordResponse = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = loginToken,
                ["Email"] = "student@EXAMPLE.test",
                ["Password"] = "Different-password-2026!"
            }));
        Assert.Equal(HttpStatusCode.OK, wrongPasswordResponse.StatusCode);
        Assert.Contains(
            "Emaili ose fjalëkalimi është i pasaktë.",
            WebUtility.HtmlDecode(await wrongPasswordResponse.Content.ReadAsStringAsync()));

        var loginResponse = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = loginToken,
                ["Email"] = "student@EXAMPLE.test",
                ["Password"] = "Original-password-2026!"
            }));
        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);
        Assert.Contains("Dil nga llogaria", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task ConcurrentDuplicateRegistrationsCreateOnlyOneAccount()
    {
        using var factory = new MovieBoxApplicationFactory(
            useTestAuthentication: false,
            interceptor: new ConcurrentRegistrationInterceptor());
        using var firstClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var secondClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var firstToken = MovieTestData.GetAntiforgeryToken(await firstClient.GetStringAsync("/Account/Register"));
        var secondToken = MovieTestData.GetAntiforgeryToken(await secondClient.GetStringAsync("/Account/Register"));
        var moviesBefore = await MovieTestData.GetSnapshotAsync(factory);

        var responses = await Task.WhenAll(
            firstClient.PostAsync("/Account/Register", new FormUrlEncodedContent(
                RegistrationForm(firstToken, "race@example.test", "Secure-test-User-2026!"))),
            secondClient.PostAsync("/Account/Register", new FormUrlEncodedContent(
                RegistrationForm(secondToken, "RACE@example.test", "Secure-test-User-2026!"))));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Redirect);
        var duplicate = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Single(Regex.Matches(
            WebUtility.HtmlDecode(await duplicate.Content.ReadAsStringAsync()),
            Regex.Escape("Ky email është përdorur tashmë.")));
        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
        Assert.Equal(1, await database.Users.CountAsync());
        Assert.Equal(moviesBefore, await MovieTestData.GetSnapshotAsync(factory));
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync("race@example.test");
        Assert.NotNull(user);
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(user));
    }

    private static Dictionary<string, string> RegistrationForm(string token, string email, string password) => new()
    {
        ["__RequestVerificationToken"] = token,
        ["Email"] = email,
        ["Password"] = password,
        ["ConfirmPassword"] = password
    };

    private sealed class ConcurrentRegistrationInterceptor : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _bothReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _count;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<ApplicationUser>()
                .Any(entry => entry.State == EntityState.Added))
            {
                if (Interlocked.Increment(ref _count) == 2)
                {
                    _bothReady.SetResult();
                }

                await _bothReady.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
            }

            return result;
        }
    }
}
