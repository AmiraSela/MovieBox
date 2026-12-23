using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieBox.Data;
using Xunit;

namespace MovieBox.Tests;

public class MovieEmptyCatalogTests
{
    [Fact]
    public async Task EmptyCatalogRemainsPublicAndHidesCreateControlFromVisitor()
    {
        using var factory = new MovieBoxApplicationFactory();
        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
            context.Movies.RemoveRange(await context.Movies.ToListAsync());
            await context.SaveChangesAsync();
        }

        using var client = factory.CreateClient();
        var list = await client.GetStringAsync("/");

        Assert.Contains("Koleksioni yt është bosh", list);
        Assert.DoesNotContain("href=\"/Movies/Create\"", list);
    }

    [Fact]
    public async Task EmptyCatalogRemainsEmptyAfterRestart()
    {
        using var factory = new MovieBoxApplicationFactory();
        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieBoxContext>();
            context.Movies.RemoveRange(await context.Movies.ToListAsync());
            await context.SaveChangesAsync();
        }

        using var restartedFactory = factory.WithWebHostBuilder(_ => { });
        using var client = restartedFactory.CreateClient();
        var list = await client.GetStringAsync("/");

        Assert.Contains("Koleksioni yt është bosh", list);
        using var scopeAfterRestart = restartedFactory.Services.CreateScope();
        var restartedContext = scopeAfterRestart.ServiceProvider.GetRequiredService<MovieBoxContext>();
        Assert.Empty(await restartedContext.Movies.ToListAsync());
    }
}
