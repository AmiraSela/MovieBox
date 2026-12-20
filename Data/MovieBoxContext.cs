using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieBox.Models;

namespace MovieBox.Data;

public class MovieBoxContext : IdentityDbContext<ApplicationUser>
{
    public MovieBoxContext(DbContextOptions<MovieBoxContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
}
