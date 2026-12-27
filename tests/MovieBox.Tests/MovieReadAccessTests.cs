using System.Net;
using Xunit;

namespace MovieBox.Tests;

public class MovieReadAccessTests
{
    [Fact]
    public async Task MissingMovieReturnsAlbanianNotFoundMessage()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Movies/Details/2147483647");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Filmi nuk u gjet.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task VisitorCanReadMoviesAndSeesNoManagementControls()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var list = await client.GetStringAsync("/");
        Assert.Contains("Interstellar", list);
        Assert.Contains("Katalogu i përbashkët i filmave", list);
        Assert.Contains("Lista e filmave", list);

        var movieId = GetFirstMovieId(list);
        var details = await client.GetStringAsync($"/Movies/Details/{movieId}");
        Assert.Contains("Interstellar", details);
        Assert.DoesNotContain("href=\"/Movies/Create\"", list);
        Assert.DoesNotContain($"href=\"/Movies/Edit/{movieId}\"", list);
        Assert.DoesNotContain($"href=\"/Movies/Delete/{movieId}\"", list);
        Assert.DoesNotContain($"href=\"/Movies/Edit/{movieId}\"", details);
    }

    [Theory]
    [InlineData("User", false)]
    [InlineData("Admin", true)]
    public async Task SignedInRolesCanReadMovies(string role, bool canManage)
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, role);

        var list = await client.GetStringAsync("/");
        Assert.Contains("Interstellar", list);

        var movieId = GetFirstMovieId(list);
        var details = await client.GetStringAsync($"/Movies/Details/{movieId}");

        Assert.Contains("Interstellar", details);
        Assert.Equal(canManage, list.Contains("href=\"/Movies/Create\"", StringComparison.Ordinal));
        Assert.Equal(canManage, list.Contains($"href=\"/Movies/Edit/{movieId}\"", StringComparison.Ordinal));
        Assert.Equal(canManage, details.Contains($"href=\"/Movies/Edit/{movieId}\"", StringComparison.Ordinal));
    }

    private static int GetFirstMovieId(string list)
    {
        var match = System.Text.RegularExpressions.Regex.Match(list, "href=\"/Movies/Details/(?<id>\\d+)\"");
        Assert.True(match.Success, "Lista nuk përmban lidhje për detajet e filmave.");
        return int.Parse(match.Groups["id"].Value, System.Globalization.CultureInfo.InvariantCulture);
    }
}
