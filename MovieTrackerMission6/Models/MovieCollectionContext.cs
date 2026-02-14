using Microsoft.EntityFrameworkCore;

namespace MovieTrackerMission6.Models
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
            : base(options)
        { }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    Category = "Action",
                    Title = "The Dark Knight",
                    Year = "2008",
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "Peak Batman"
                },
                new Movie
                {
                    MovieId = 2,
                    Category = "Sci-Fi",
                    Title = "Interstellar",
                    Year = "2014",
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "No time"
                },
                new Movie
                {
                    MovieId = 3,
                    Category = "Animation",
                    Title = "Spider-Verse",
                    Year = "2018",
                    Director = "Bob Persichetti",
                    Rating = "PG",
                    Edited = false,
                    LentTo = null,
                    Notes = "Style GOAT"
                }
            );
        }
    }
}
