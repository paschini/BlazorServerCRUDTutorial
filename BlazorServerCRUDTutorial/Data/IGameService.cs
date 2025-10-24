namespace BlazorServerCRUDTutorial.Data;

public interface IGameService
{
    List<Game> Games { get; set; }
    Task<List<Game>> LoadGames();
}