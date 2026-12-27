using System.Net;
using Xunit;

namespace MovieBox.Tests;

public class MovieManagementTests
{
    [Fact]
    public async Task AdminCanCreateViewEditAndDeleteMovie()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.RoleHeader, "Admin");

        var createPage = await client.GetStringAsync("/Movies/Create");
        Assert.Contains("I shikuar", WebUtility.HtmlDecode(createPage));
        var createToken = MovieTestData.GetAntiforgeryToken(createPage);
        var createResponse = await client.PostAsync(
            "/Movies/Create",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = createToken,
                ["Title"] = "Test Film",
                ["Genre"] = "Dramë",
                ["Year"] = "2024",
                ["IsWatched"] = "false",
                ["Notes"] = "Test note"
            }));

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Redirect,
            $"Status: {createResponse.StatusCode}; {System.Net.WebUtility.HtmlDecode(await createResponse.Content.ReadAsStringAsync())}");
        var createdMovie = Assert.Single(await MovieTestData.GetSnapshotAsync(factory), movie => movie.Title == "Test Film");
        Assert.False(createdMovie.IsWatched);
        Assert.Equal("Test note", createdMovie.Notes);
        var details = await client.GetStringAsync($"/Movies/Details/{createdMovie.Id}");
        Assert.Contains("Test Film", details);

        var editPage = await client.GetStringAsync($"/Movies/Edit/{createdMovie.Id}");
        var editToken = MovieTestData.GetAntiforgeryToken(editPage);
        var editResponse = await client.PostAsync(
            $"/Movies/Edit/{createdMovie.Id}",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = editToken,
                ["Id"] = createdMovie.Id.ToString(),
                ["Title"] = "Updated Test Film",
                ["Genre"] = "Dramë",
                ["Year"] = "2025",
                ["IsWatched"] = "true",
                ["Notes"] = "Updated note"
            }));

        Assert.Equal(HttpStatusCode.Redirect, editResponse.StatusCode);
        var updatedMovie = Assert.Single(await MovieTestData.GetSnapshotAsync(factory), movie => movie.Id == createdMovie.Id);
        Assert.Equal("Updated Test Film", updatedMovie.Title);
        Assert.Equal(2025, updatedMovie.Year);
        Assert.True(updatedMovie.IsWatched);

        var deletePage = await client.GetStringAsync($"/Movies/Delete/{createdMovie.Id}");
        Assert.Contains("Ky veprim e heq filmin për të gjithë", WebUtility.HtmlDecode(deletePage));
        var deleteToken = MovieTestData.GetAntiforgeryToken(deletePage);
        var deleteResponse = await client.PostAsync(
            $"/Movies/Delete/{createdMovie.Id}",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = deleteToken,
                ["Id"] = createdMovie.Id.ToString()
            }));

        Assert.Equal(HttpStatusCode.Redirect, deleteResponse.StatusCode);
        Assert.DoesNotContain(await MovieTestData.GetSnapshotAsync(factory), movie => movie.Id == createdMovie.Id);
    }
}
