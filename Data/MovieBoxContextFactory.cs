using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MovieBox.Data;

public sealed class MovieBoxContextFactory : IDesignTimeDbContextFactory<MovieBoxContext>
{
    public MovieBoxContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("MovieBoxConnection")
            ?? throw new InvalidOperationException("Mungon konfigurimi i lidhjes me bazën e të dhënave.");
        var options = new DbContextOptionsBuilder<MovieBoxContext>()
            .UseSqlite(connectionString)
            .Options;

        return new MovieBoxContext(options);
    }
}
