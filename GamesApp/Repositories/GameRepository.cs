using GamesApp.Data;
using GamesApp.Models.GameModels;
using Microsoft.EntityFrameworkCore;

namespace GamesApp.Repositories
{
    public class GameRepository(GameContext _context) : IGameRepository
    {
        public async Task<bool> Create(CreateGameDTOs newGame, string userId)
        {

            Game game = new()
            {
                Name = newGame.Name,
                Description = newGame.Description,
                Editor = newGame.Editor,
                Quantity = newGame.Quantity,
                Price = newGame.Price,
                ImageUrl = newGame.ImageUrl,
                UserId = userId
            };

            _context.Games.Add(game);
            await _context.SaveChangesAsync();

            if (game.Id == 0)
            {
                return false;
            }

            return true;
        }

        public async Task<IEnumerable<Game>> GetGamesByUserId(string userId)
        {
            return await _context.Games
                .Where(g => g.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> Delete(int id)
        {
            Game? game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id);
            
            if(game == null)
            {
                return false;
            }

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Game?> GetById(int id)
        {
            Game? game = await _context.Games.FirstOrDefaultAsync(g => g.Id == id);

            if (game == null)
            {
                return null;
            }
            return game;
        }

        public async Task<IEnumerable<Game>> GetGames()
        {
            return await _context.Games.ToListAsync();
        }

        public async Task<bool> Update(UpdateGameDTOs updatedGame)
        {
            Game? game = await _context.Games.FirstOrDefaultAsync(g => g.Id == updatedGame.Id);
            if (game == null)
            {
                return false;
            }
            game.Name = updatedGame.Name;
            game.Description = updatedGame.Description;
            game.Quantity = updatedGame.Quantity;
            game.ImageUrl = updatedGame.ImageUrl;
            game.Price = updatedGame.Price;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
