using Microsoft.EntityFrameworkCore;

namespace BlazorServerCRUDTutorial.Data;

public class GameService : IGameService
{
    private readonly DataContext _context;
    
    public GameService(DataContext context)
    {
        _context = context;
        _context.Database.EnsureCreated(); // makes sure the database is created and data is there cuz InMemory
    }

    public List<Game> Games { get; set; } = new List<Game>(); // Redundant type specification
    // public List<Game> Games { get; set; } = [];
    
    public async Task<List<Game>> LoadGames()
    {
        Games = await _context.Games.ToListAsync();
        return Games;
    }
}