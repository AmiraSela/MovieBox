using Microsoft.EntityFrameworkCore;
using MovieBox.Data;
using MovieBox.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MovieBoxContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieBoxConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
    database.Database.EnsureCreated();

    if (!database.Movies.Any())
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

        database.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

app.Run();
