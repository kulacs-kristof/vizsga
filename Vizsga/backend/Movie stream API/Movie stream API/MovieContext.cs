using Microsoft.EntityFrameworkCore;

namespace Movie_stream_API
{
    public class MovieContext : DbContext
    {
        private DbSet<Movie> movie {  get; set; }
        private DbSet<Genre> genre { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL("server=localhost;user=root;database=movies;pwd=;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie {id=1, title="Spiderman", releaseYear=2022, duration=150, rating=7.8, genreId=1, description="hsdhsadjhsajdkskasksd ksdakasdKASDK", poster="XY.JPG" },
                new Movie {id=2, title="Scream 5", releaseYear=2023, duration=110, rating=8.8, genreId=2, description="hsdhsadjhsajdkskasksd ksdakasdKASDK", poster="pz.JPG" }
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { id=1, name="action"},
                new Genre { id=2, name="horror"}
            );
        }
    }
}
