using GamesApp.Models.GameModels;

namespace GamesApp.Repositories
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetGames();
        Task<IEnumerable<Game>> GetGamesByUserId(string userId);
        Task<Game?> GetById(int id);
        Task<bool> Create(CreateGameDTOs newGame, string userId);
        Task<bool> Update(UpdateGameDTOs updatedGame);
        Task<bool> Delete(int id);
    }
}
