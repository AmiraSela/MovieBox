using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieBox.Data;
using Xunit;

namespace MovieBox.Tests;

public class MovieMigrationTests
{
    [Fact]
    public async Task FreshDatabase_AppliesCatalogAndIdentityMigrations()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<MovieBoxContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new MovieBoxContext(options);

        await context.Database.MigrateAsync();

        var tables = await GetTableNamesAsync(context);
        Assert.Contains("Movies", tables);
        Assert.Contains("AspNetUsers", tables);
        Assert.Contains("AspNetUserRoles", tables);
    }

    [Fact]
    public async Task ExistingMovieSchema_BaselinesAndPreservesAllRows()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<MovieBoxContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new MovieBoxContext(options);
        var baselineMigration = context.Database.GetMigrations().First();

        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE "Movies" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Movies" PRIMARY KEY AUTOINCREMENT,
                "Title" TEXT NOT NULL,
                "Genre" TEXT NOT NULL,
                "Year" INTEGER NOT NULL,
                "IsWatched" INTEGER NOT NULL,
                "Notes" TEXT NULL
            );
            """);
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO \"Movies\" VALUES (1, {"Interstellar"}, {"Fantashkencë"}, 2014, 1, {"Një udhëtim për të gjetur një shtëpi të re për njerëzimin."})");
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO \"Movies\" VALUES (2, {"Titanic"}, {"Romancë"}, 1997, 1, {"Një histori dashurie në bordin e anijes së famshme."})");
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO \"Movies\" VALUES (5, {"Inception"}, {"Fantashkencë"}, 2010, 0, {"Një ekip përpiqet të mbjellë një ide në ëndrrën e dikujt."})");
        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            """);
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO \"__EFMigrationsHistory\" VALUES ({baselineMigration}, {"10.0.16"})");

        await context.Database.MigrateAsync();

        var actualRows = await context.Movies
            .OrderBy(movie => movie.Id)
            .Select(movie => new
            {
                movie.Id,
                movie.Title,
                movie.Genre,
                movie.Year,
                movie.IsWatched,
                movie.Notes
            })
            .ToListAsync();
        var expectedRows = new[]
        {
            new MovieRow(1, "Interstellar", "Fantashkencë", 2014, true, "Një udhëtim për të gjetur një shtëpi të re për njerëzimin."),
            new MovieRow(2, "Titanic", "Romancë", 1997, true, "Një histori dashurie në bordin e anijes së famshme."),
            new MovieRow(5, "Inception", "Fantashkencë", 2010, false, "Një ekip përpiqet të mbjellë një ide në ëndrrën e dikujt.")
        };
        var actualMovieRows = actualRows
            .Select(movie => new MovieRow(movie.Id, movie.Title, movie.Genre, movie.Year, movie.IsWatched, movie.Notes))
            .ToList();
        var tables = await GetTableNamesAsync(context);

        Assert.Equal(expectedRows, actualMovieRows);
        Assert.Contains("AspNetUsers", tables);
        Assert.Contains("AspNetUserRoles", tables);
    }

    private static async Task<HashSet<string>> GetTableNamesAsync(MovieBoxContext context)
    {
        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table'";
        await using var reader = await command.ExecuteReaderAsync();

        var names = new HashSet<string>();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private sealed record MovieRow(int Id, string Title, string Genre, int Year, bool IsWatched, string? Notes);
}
