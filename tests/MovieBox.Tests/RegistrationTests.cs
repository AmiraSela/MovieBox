using System.Data.Common;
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
        Assert.Contains("Krijo një llogari për t'u identifikuar në MovieBox.", WebUtility.HtmlDecode(registerPage));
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
    public async Task ApostropheEmailCanRegisterAndSignInWithoutDuplicatingExistingAccounts()
    {
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var token = MovieTestData.GetAntiforgeryToken(await client.GetStringAsync("/Account/Register"));
        var moviesBefore = await MovieTestData.GetSnapshotAsync(factory);
        var existing = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(token, "existing@example.test", "Existing-password-2026!")));
        var registration = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(token, "o'connor@example.test", "Sample-password-2026!")));
        var duplicate = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(token, "O'CONNOR@example.test", "Other-password-2026!")));

        Assert.Equal(HttpStatusCode.Redirect, existing.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, registration.StatusCode);
        Assert.Equal(HttpStatusCode.OK, duplicate.StatusCode);
        Assert.Single(Regex.Matches(
            WebUtility.HtmlDecode(await duplicate.Content.ReadAsStringAsync()),
            Regex.Escape("Ky email është përdorur tashmë.")));
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync("O'CONNOR@example.test");
        var existingUser = await userManager.FindByEmailAsync("existing@example.test");
        Assert.NotNull(user);
        Assert.NotNull(existingUser);
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(user));
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(existingUser));
        Assert.True(await userManager.CheckPasswordAsync(existingUser, "Existing-password-2026!"));
        Assert.Equal(2, await scope.ServiceProvider.GetRequiredService<MovieBoxContext>().Users.CountAsync());
        Assert.Equal(moviesBefore, await MovieTestData.GetSnapshotAsync(factory));

        var loginToken = MovieTestData.GetAntiforgeryToken(await client.GetStringAsync("/Account/Login"));
        var login = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = loginToken,
            ["Email"] = "O'CONNOR@example.test",
            ["Password"] = "Sample-password-2026!"
        }));
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.Contains("Dil nga llogaria", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task RoleAssignmentExceptionRollsBackNewAccountWithoutChangingExistingData()
    {
        var interceptor = new RoleAssignmentFailureInterceptor();
        using var factory = new MovieBoxApplicationFactory(useTestAuthentication: false, interceptor: interceptor);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var token = MovieTestData.GetAntiforgeryToken(await client.GetStringAsync("/Account/Register"));
        var moviesBefore = await MovieTestData.GetSnapshotAsync(factory);
        var existing = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(
            RegistrationForm(token, "existing@example.test", "Existing-password-2026!")));
        Assert.Equal(HttpStatusCode.Redirect, existing.StatusCode);
        interceptor.Enabled = true;

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.PostAsync("/Account/Register", new FormUrlEncodedContent(
                RegistrationForm(token, "failure@example.test", "Sample-password-2026!"))));
        Assert.Equal("Gabim i simuluar gjatë caktimit të rolit.", exception.Message);

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Null(await userManager.FindByEmailAsync("failure@example.test"));
        var existingUser = await userManager.FindByEmailAsync("existing@example.test");
        Assert.NotNull(existingUser);
        Assert.Equal(new[] { "User" }, await userManager.GetRolesAsync(existingUser));
        Assert.True(await userManager.CheckPasswordAsync(existingUser, "Existing-password-2026!"));
        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<MovieBoxContext>().Users.CountAsync());
        Assert.Equal(moviesBefore, await MovieTestData.GetSnapshotAsync(factory));
    }

    [Fact]
    public async Task ConcurrentDuplicateRegistrationsCreateOnlyOneAccount()
    {
        var interceptor = new ConcurrentRegistrationInterceptor();
        using var factory = new MovieBoxApplicationFactory(
            useTestAuthentication: false,
            interceptor: interceptor);
        using var firstClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var secondClient = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var firstToken = MovieTestData.GetAntiforgeryToken(await firstClient.GetStringAsync("/Account/Register"));
        var secondToken = MovieTestData.GetAntiforgeryToken(await secondClient.GetStringAsync("/Account/Register"));
        var moviesBefore = await MovieTestData.GetSnapshotAsync(factory);
        interceptor.Enabled = true;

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

    private sealed class RoleAssignmentFailureInterceptor : SaveChangesInterceptor
    {
        public bool Enabled { get; set; }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (Enabled && eventData.Context!.ChangeTracker.Entries<IdentityUserRole<string>>()
                .Any(entry => entry.State == EntityState.Added))
            {
                throw new InvalidOperationException("Gabim i simuluar gjatë caktimit të rolit.");
            }

            return ValueTask.FromResult(result);
        }
    }

    private sealed class ConcurrentRegistrationInterceptor : DbConnectionInterceptor
    {
        private readonly TaskCompletionSource _bothReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _count;
        public bool Enabled { get; set; }

        public override async ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            if (Enabled && Volatile.Read(ref _count) < 2)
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
