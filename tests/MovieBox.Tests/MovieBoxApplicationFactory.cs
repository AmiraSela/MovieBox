using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MovieBox.Data;
using System.Security.Claims;

namespace MovieBox.Tests;

public sealed class MovieBoxApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"moviebox-tests-{Guid.NewGuid():N}.db");
    private readonly bool _useTestAuthentication;
    private readonly string _environment;
    private readonly IInterceptor? _interceptor;

    public MovieBoxApplicationFactory(
        bool useTestAuthentication = true,
        string environment = "Testing",
        IInterceptor? interceptor = null)
    {
        _useTestAuthentication = useTestAuthentication;
        _environment = environment;
        _interceptor = interceptor;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            Pooling = false
        }.ToString();

        builder.UseEnvironment(_environment);
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MovieBoxConnection"] = connectionString
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<MovieBoxContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<MovieBoxContext>>();
            services.RemoveAll<MovieBoxContext>();
            services.AddDbContext<MovieBoxContext>(options =>
            {
                options.UseSqlite(connectionString);
                if (_interceptor is not null)
                {
                    options.AddInterceptors(_interceptor);
                }
            });

            if (_useTestAuthentication)
            {
                services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                        options.DefaultForbidScheme = IdentityConstants.ApplicationScheme;
                    })
                    .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                        TestAuthenticationHandler.SchemeName,
                        _ => { });
            }
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            foreach (var path in new[] { _databasePath, $"{_databasePath}-shm", $"{_databasePath}-wal" })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}

public sealed class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "MovieBoxTest";
    public const string RoleHeader = "X-MovieBox-Test-Role";
    public const string UserIdHeader = "X-MovieBox-Test-UserId";

    public TestAuthenticationHandler(
        Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options,
        Microsoft.Extensions.Logging.ILoggerFactory logger,
        System.Text.Encodings.Web.UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(RoleHeader, out var role))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var roleName = role.ToString();
        if (roleName != "Admin" && roleName != "User")
        {
            return Task.FromResult(AuthenticateResult.Fail("Roli i testimit nuk është i vlefshëm."));
        }

        var userId = Request.Headers.TryGetValue(UserIdHeader, out var userIdHeader)
            ? userIdHeader.ToString()
            : "test-account";
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, "test@example.test"),
            new Claim(ClaimTypes.Email, "test@example.test"),
            new Claim(ClaimTypes.Role, roleName)
        };
        var identity = new System.Security.Claims.ClaimsIdentity(claims, SchemeName);
        var principal = new System.Security.Claims.ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
