using Microsoft.EntityFrameworkCore;

// Database context for the application.
// Connects the Movie model to the SQLite database using Entity Framework Core.

namespace Mission06_Jeon.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}