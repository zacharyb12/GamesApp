using GamesApp.Models.GameModels;
using GamesApp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GamesApp.Controllers
{
    public class GameController(IGameRepository _repository) : Controller
    {
        // GET: GameController
        public async Task<ActionResult> Index()
        {
            IEnumerable<Game> games = await _repository.GetGames();

            return View(games);
        }

        // GET: GameController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            Game? game = await _repository.GetById(id);

            if(game == null)
            {
                return RedirectToAction("Index");
            }

            return View(game);
        }


        // GET: GameController/MyGames
        // Affiche uniquement les jeux de l'utilisateur connecté
        [Authorize]
        public async Task<ActionResult> MyGames()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            IEnumerable<Game> games = await _repository.GetGamesByUserId(userId!);

            return View(games);
        }


        // GET: GameController/Create
        [Authorize]
        public ActionResult Create()
        {
            return View(new CreateGameDTOs());
        }

        // POST: GameController/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateGameDTOs newGame)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return View(newGame);
                }
                // récupérer l'ID de l'utilisateur connecté
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                bool created = await _repository.Create(newGame, userId!);

                if (!created)
                {
                    return View(newGame);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(newGame);
            }
        }


        // GET: GameController/Edit/5
        [Authorize]
        public async Task<ActionResult> Edit(int id)
        {
            Game? game = await _repository.GetById(id);

            if(game == null)
            {
                return RedirectToAction("Index");
            }

            // Seul le propriétaire du jeu ou un admin peut modifier
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (game.UserId != userId && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            UpdateGameDTOs gameToUpdate = new()
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                Quantity = game.Quantity,
                ImageUrl = game.ImageUrl,
                Price = game.Price
            };

            return View(gameToUpdate);
        }

        // POST: GameController/Edit/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(UpdateGameDTOs updatedGame)
        {
            try
            {
                // On recharge le jeu pour contrôler le propriétaire côté serveur
                Game? game = await _repository.GetById(updatedGame.Id);

                if (game == null)
                {
                    return RedirectToAction("Index");
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (game.UserId != userId && !User.IsInRole("Admin"))
                {
                    return RedirectToAction("AccessDenied", "Auth");
                }

                bool response = await _repository.Update(updatedGame);

                if (!response)
                {
                    return View(updatedGame);
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View(updatedGame);
            }
        }



        // GET: GameController/Delete/5
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            Game? game = await _repository.GetById(id);

            if(game == null)
            {
                return RedirectToAction("Index");
            }

            // Seul le propriétaire du jeu ou un admin peut supprimer
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (game.UserId != userId && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            return View(game);
        }

        // POST: GameController/Delete/5
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Game game)
        {
            try
            {
                // On recharge le jeu depuis la base pour valider le propriétaire
                Game? gameDb = await _repository.GetById(game.Id);

                if (gameDb == null)
                {
                    return RedirectToAction("Index");
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (gameDb.UserId != userId && !User.IsInRole("Admin"))
                {
                    return RedirectToAction("AccessDenied", "Auth");
                }

                bool response = await _repository.Delete(game.Id);

                if (!response)
                {
                    return View(game);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(game);
            }
        }


    }
}
