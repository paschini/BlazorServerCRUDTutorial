using Microsoft.EntityFrameworkCore;

namespace BlazorServerCRUDTutorial.Data;

// Model :)
public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>().HasData(
            new Game { Id = 1, Name = "Super Mario Bros.", Developer = "Nintendo", ReleaseDate = new DateTime(1985, 1, 1) },
            new Game { Id = 2, Name = "Super Mario World", Developer = "Nintendo", ReleaseDate = new DateTime(1985, 1, 1) },
            new Game { Id = 3, Name = "Pokemon Red and Blue", Developer = "Nintendo", ReleaseDate = new DateTime(1996, 1, 1) },
            new Game { Id = 4, Name = "Horizon Zero Dawn", Developer = "PlayStation", ReleaseDate = new DateTime(2012, 1, 1) }
            );
    }

    public DbSet<Game> Games => Set<Game>();
}