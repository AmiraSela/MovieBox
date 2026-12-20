using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Data;
using Xunit;

namespace MovieBox.Tests;

public class MovieSearchTests
{
    [Fact]
    public async Task TitleSearchMatchesTrimmedPartialTextWithoutCaseSensitivity()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetStringAsync(
            "/?Title=" + Uri.EscapeDataString("  STELLAR  "));

        Assert.Contains("Interstellar", response);
        Assert.DoesNotContain("Titanic", response);
        Assert.DoesNotContain("Inception", response);
    }

    [Fact]
    public async Task GenreSearchMatchesAlbanianTextWithoutCaseSensitivity()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetStringAsync(
            "/?Genre=" + Uri.EscapeDataString("FANTASHKENCË"));

        Assert.Contains("Interstellar", response);
        Assert.Contains("Inception", response);
        Assert.DoesNotContain("Titanic", response);
    }

    [Fact]
    public async Task OverlongTitleAndGenreSearchesShowAlbanianValidation()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        var title = new string('x', 101);
        var genre = new string('y', 51);

        var response = await client.GetStringAsync(
            "/?Title=" + Uri.EscapeDataString(title) +
            "&Genre=" + Uri.EscapeDataString(genre));
        var html = WebUtility.HtmlDecode(response);

        Assert.Contains("Kërkimi i titullit nuk mund të jetë më i gjatë se 100 karaktere.", html);
        Assert.Contains("Kërkimi i zhanrit nuk mund të jetë më i gjatë se 50 karaktere.", html);
    }

    [Fact]
    public async Task FilterFormIncludesClientSideAlbanianValidation()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var html = await client.GetStringAsync("/");
        var decodedHtml = WebUtility.HtmlDecode(html);

        Assert.Contains("data-val-length-max=\"100\"", decodedHtml);
        Assert.Contains("data-val-length-max=\"50\"", decodedHtml);
        Assert.Contains("data-val-length=\"Kërkimi i titullit nuk mund të jetë më i gjatë se 100 karaktere.\"", decodedHtml);
        Assert.Contains("jquery-validation-unobtrusive", decodedHtml);
    }

    [Fact]
    public async Task WatchedStatusFiltersAndDefaultShowExpectedMovies()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var watched = await client.GetStringAsync("/?WatchedStatus=watched");
        var unwatched = await client.GetStringAsync("/?WatchedStatus=unwatched");
        var all = await client.GetStringAsync("/?WatchedStatus=all");
        var defaultList = await client.GetStringAsync("/");

        Assert.Contains("Interstellar", watched);
        Assert.Contains("Titanic", watched);
        Assert.DoesNotContain("Inception", watched);

        Assert.Contains("Inception", unwatched);
        Assert.DoesNotContain("Interstellar", unwatched);
        Assert.DoesNotContain("Titanic", unwatched);

        Assert.Contains("Interstellar", all);
        Assert.Contains("Titanic", all);
        Assert.Contains("Inception", all);
        Assert.Contains("Interstellar", defaultList);
        Assert.Contains("Titanic", defaultList);
        Assert.Contains("Inception", defaultList);
    }

    [Fact]
    public async Task InvalidWatchedStatusShowsAlbanianValidation()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetStringAsync("/?WatchedStatus=invalid");
        var html = WebUtility.HtmlDecode(response);

        Assert.Contains("Zgjidhni një status të vlefshëm të shikimit.", html);
    }

    [Fact]
    public async Task CombinedFiltersMatchEveryCriterionAndPreserveSorting()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var sortedGenres = await client.GetStringAsync("/?Genre=fantashkenc%C3%AB");
        var response = await client.GetStringAsync(
            "/?Title=inter&Genre=fantashkenc%C3%AB&WatchedStatus=watched");

        Assert.True(sortedGenres.IndexOf("Interstellar", StringComparison.Ordinal)
            < sortedGenres.IndexOf("Inception", StringComparison.Ordinal));
        Assert.Contains("Interstellar", response);
        Assert.DoesNotContain("Inception", response);
        Assert.DoesNotContain("Titanic", response);
    }

    [Fact]
    public async Task ResetReturnsTheFullListAndDefaultFilterValues()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        var filtered = await client.GetStringAsync("/?Title=Titanic&WatchedStatus=watched");
        var resetLink = Regex.Match(
            filtered,
            "href=\"(?<url>[^\"]+)\"[^>]*>Pastro filtrat</a>",
            RegexOptions.CultureInvariant);
        Assert.True(resetLink.Success, "Lista nuk përmban lidhjen për pastrimin e filtrave.");

        var reset = await client.GetStringAsync(resetLink.Groups["url"].Value);

        Assert.Contains("Interstellar", reset);
        Assert.Contains("Titanic", reset);
        Assert.Contains("Inception", reset);
        Assert.Contains("value=\"all\" selected=\"selected\"", reset);
    }

    [Fact]
    public async Task NoResultsAndEmptyCatalogUseDifferentAlbanianMessages()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var noResults = await client.GetStringAsync("/?Title=film-qe-nuk-ekziston");

        Assert.Contains("Nuk u gjet asnjë film me këto filtra.", noResults);
        Assert.DoesNotContain("Koleksioni yt është bosh", noResults);

        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
            context.Movies.RemoveRange(await context.Movies.ToListAsync());
            await context.SaveChangesAsync();
        }

        var emptyCollection = await client.GetStringAsync("/");

        Assert.Contains("Koleksioni yt është bosh", emptyCollection);
        Assert.DoesNotContain("Nuk u gjet asnjë film me këto filtra.", emptyCollection);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("User", false)]
    [InlineData("Admin", true)]
    public async Task SearchRemainsPublicAndRoleControlsRemainUnchanged(string? role, bool canManage)
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        if (role is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, role);
        }

        var response = await client.GetStringAsync("/?Title=Inter");

        Assert.Contains("Interstellar", response);
        Assert.Equal(canManage, response.Contains("href=\"/Movies/Create\"", StringComparison.Ordinal));
    }
}
