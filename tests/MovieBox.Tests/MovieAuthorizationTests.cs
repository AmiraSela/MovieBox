using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace MovieBox.Tests;

public class MovieAuthorizationTests
{
    [Fact]
    public async Task VisitorCannotGetOrPostMovieWriteActions()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var before = await MovieTestData.GetSnapshotAsync(factory);
        var movieId = before.First().Id;

        var getPaths = new[]
        {
            "/Movies/Create",
            $"/Movies/Edit/{movieId}",
            $"/Movies/Delete/{movieId}"
        };
        foreach (var path in getPaths)
        {
            var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/Login", response.Headers.Location?.AbsolutePath);
        }

        var postRequests = new[]
        {
            ("/Movies/Create", new Dictionary<string, string>
            {
                ["Title"] = "Test Film",
                ["Genre"] = "Dramë",
                ["Year"] = "2024",
                ["IsWatched"] = "false",
                ["Notes"] = "Test"
            }),
            ($"/Movies/Edit/{movieId}", new Dictionary<string, string>
            {
                ["Id"] = movieId.ToString(),
                ["Title"] = "Changed Film",
                ["Genre"] = "Dramë",
                ["Year"] = "2024",
                ["IsWatched"] = "false",
                ["Notes"] = "Changed"
            }),
            ($"/Movies/Delete/{movieId}", new Dictionary<string, string>
            {
                ["Id"] = movieId.ToString()
            })
        };

        foreach (var (path, form) in postRequests)
        {
            var response = await client.PostAsync(path, new FormUrlEncodedContent(form));
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/Login", response.Headers.Location?.AbsolutePath);
        }

        var after = await MovieTestData.GetSnapshotAsync(factory);
        Assert.Equal(before, after);
    }
}
