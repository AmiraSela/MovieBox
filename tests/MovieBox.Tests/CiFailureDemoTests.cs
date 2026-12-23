using System.Net;
using Xunit;

namespace MovieBox.Tests;

public class CiFailureDemoTests
{
    [Fact]
    public async Task HomePageReturnsTheMovieCatalog()
    {
        using var factory = new MovieBoxApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Interstellar", content);
    }
}
