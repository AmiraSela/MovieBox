using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Data;

namespace MovieBox.Tests;

internal static class MovieTestData
{
    public static async Task<MovieSnapshot[]> GetSnapshotAsync(MovieBoxApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();

        return await context.Movies
            .OrderBy(movie => movie.Id)
            .Select(movie => new MovieSnapshot(
                movie.Id,
                movie.Title,
                movie.Genre,
                movie.Year,
                movie.IsWatched,
                movie.Notes))
            .ToArrayAsync();
    }

    public static string GetAntiforgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "<input[^>]*name=\"__RequestVerificationToken\"[^>]*value=\"(?<token>[^\"]+)\"",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            throw new InvalidOperationException("Nuk u gjet tokeni i verifikimit në formular.");
        }

        return WebUtility.HtmlDecode(match.Groups["token"].Value);
    }

    public sealed record MovieSnapshot(
        int Id,
        string Title,
        string Genre,
        int Year,
        bool IsWatched,
        string? Notes);
}
