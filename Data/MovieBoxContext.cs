using Microsoft.EntityFrameworkCore;
using MovieBox.Models;

namespace MovieBox.Data;

public class MovieBoxContext : DbContext
{
    public MovieBoxContext(DbContextOptions<MovieBoxContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
}
