using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieBox.Data;
using MovieBox.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MovieBoxConnection")
    ?? throw new InvalidOperationException("Mungon konfigurimi i lidhjes me bazën e të dhënave.");
var databasePath = new SqliteConnectionStringBuilder(connectionString).DataSource;
if (!string.IsNullOrWhiteSpace(databasePath) && databasePath != ":memory:")
{
    var databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
    if (!string.IsNullOrEmpty(databaseDirectory))
    {
        Directory.CreateDirectory(databaseDirectory);
    }
}

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MovieBoxContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        // Emri i përdoruesit është emaili, i cili validohet veçmas.
        options.User.AllowedUserNameCharacters = string.Empty;
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<MovieBoxContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.SecurePolicy = builder.Environment.IsProduction()
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
    var isNewDatabase = !(await database.Database.GetAppliedMigrationsAsync()).Any();
    await database.Database.MigrateAsync();
    await IdentityInitializer.InitializeAsync(app.Services, builder.Configuration);

    if (isNewDatabase && !await database.Movies.AnyAsync())
    {
        database.Movies.AddRange(
            new Movie
            {
                Title = "Interstellar",
                Genre = "Fantashkencë",
                Year = 2014,
                IsWatched = true,
                Notes = "Një udhëtim për të gjetur një shtëpi të re për njerëzimin."
            },
            new Movie
            {
                Title = "Titanic",
                Genre = "Romancë",
                Year = 1997,
                IsWatched = true,
                Notes = "Një histori dashurie në bordin e anijes së famshme."
            },
            new Movie
            {
                Title = "Inception",
                Genre = "Fantashkencë",
                Year = 2010,
                IsWatched = false,
                Notes = "Një ekip përpiqet të mbjellë një ide në ëndrrën e dikujt."
            });

        await database.SaveChangesAsync();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

await app.RunAsync();

public partial class Program
{
}
