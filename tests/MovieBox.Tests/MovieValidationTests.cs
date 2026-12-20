using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace MovieBox.Tests;

public class MovieValidationTests
{
    [Fact]
    public async Task RejectsMovieValuesOutsideCanonicalFieldBounds()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, "Admin");
        var before = await MovieTestData.GetSnapshotAsync(factory);
        var createPage = await client.GetStringAsync("/Movies/Create");
        var token = MovieTestData.GetAntiforgeryToken(createPage);

        var response = await client.PostAsync(
            "/Movies/Create",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Title"] = new string('T', 101),
                ["Genre"] = new string('G', 51),
                ["Year"] = "2027",
                ["IsWatched"] = "false",
                ["Notes"] = new string('N', 301)
            }));
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        var messages = Regex.Matches(html, "<span[^>]*validation-message[^>]*>(?<message>.*?)</span>")
            .Select(match => match.Groups["message"].Value)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Titulli nuk mund të jetë më i gjatë se 100 karaktere.", messages);
        Assert.Contains("Zhanri nuk mund të jetë më i gjatë se 50 karaktere.", messages);
        Assert.Contains("Viti duhet të jetë nga 1900 deri në 2026.", messages);
        Assert.Contains("Shënimet nuk mund të jenë më të gjata se 300 karaktere.", messages);
        Assert.Equal(before, await MovieTestData.GetSnapshotAsync(factory));
    }

    [Fact]
    public async Task RejectsMissingRequiredMovieFieldsInAlbanian()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, "Admin");
        var before = await MovieTestData.GetSnapshotAsync(factory);
        var createPage = await client.GetStringAsync("/Movies/Create");
        var token = MovieTestData.GetAntiforgeryToken(createPage);

        var response = await client.PostAsync(
            "/Movies/Create",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Title"] = string.Empty,
                ["Genre"] = string.Empty,
                ["Year"] = "2024",
                ["IsWatched"] = "false",
                ["Notes"] = string.Empty
            }));
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        var messages = Regex.Matches(html, "<span[^>]*validation-message[^>]*>(?<message>.*?)</span>")
            .Select(match => match.Groups["message"].Value)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Titulli është i detyrueshëm.", messages);
        Assert.Contains("Zhanri është i detyrueshëm.", messages);
        Assert.Equal(before, await MovieTestData.GetSnapshotAsync(factory));
    }
}
