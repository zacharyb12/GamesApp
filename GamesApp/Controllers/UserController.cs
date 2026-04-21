using GamesApp.Data;
using GamesApp.Models.UserModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;

namespace GamesApp.Controllers
{
    [Authorize]
    public class UserController(UserManager<User> _userManager, GameContext _context, RoleManager<IdentityRole> _roleManager) : Controller
    {

        // GET: UserController/Details/abc-123
        public async Task<ActionResult> Details(string id)
        {
            // On récupère l'utilisateur avec ses jeux (Include)
            User? user = await _context.Users
                .Include(u => u.MyGames)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return RedirectToAction("Index", "Game");
            }

            return View(user);
        }


        // GET: UserController/Edit/abc-123
        public async Task<ActionResult> Edit(string id)
        {
            User? user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return RedirectToAction("Index", "Game");
            }

            // Seul le propriétaire ou un admin peut modifier
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user.Id != currentUserId && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            UpdateUserDTOs userToUpdate = new()
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty
            };

            // Fournit la liste des rôles disponibles à la vue (utile pour les admins)
            await LoadRolesAsync();

            return View(userToUpdate);
        }

        // Charge les rôles dans ViewData pour le <select> de la vue Edit
        private async Task LoadRolesAsync()
        {
            var allRoles = await _roleManager.Roles
                .Select(r => r.Name!)
                .ToListAsync();
            ViewData["AllRoles"] = allRoles;
        }


        // POST: UserController/Edit/abc-123
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(UpdateUserDTOs updatedUser)
        {
            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return View(updatedUser);
            }

            try
            {
                User? user = await _userManager.FindByIdAsync(updatedUser.Id);

                if (user == null)
                {
                    return RedirectToAction("Index", "Game");
                }

                // Sécurité : seul le propriétaire ou un admin peut modifier
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (user.Id != currentUserId && !User.IsInRole("Admin"))
                {
                    return RedirectToAction("AccessDenied", "Auth");
                }

                // Met à jour les champs modifiables
                user.Email = updatedUser.Email;
                user.UserName = updatedUser.Email;
                user.Nom = updatedUser.Nom;
                user.Prenom = updatedUser.Prenom;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    foreach (var err in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    await LoadRolesAsync();
                    return View(updatedUser);
                }

                // Gestion du rôle (admin uniquement)
                if (User.IsInRole("Admin"))
                {
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    var newRole = updatedUser.Role ?? string.Empty;

                    // Si admin a choisi "-- Aucun --" → on retire tous les rôles existants
                    if (string.IsNullOrWhiteSpace(newRole) && currentRoles.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    }
                    // Sinon si le rôle a changé → on remplace
                    else if (!string.IsNullOrWhiteSpace(newRole) && !currentRoles.Contains(newRole))
                    {
                        if (currentRoles.Any())
                        {
                            await _userManager.RemoveFromRolesAsync(user, currentRoles);
                        }

                        // Crée le rôle s'il n'existe pas
                        if (!await _roleManager.RoleExistsAsync(newRole))
                        {
                            await _roleManager.CreateAsync(new IdentityRole(newRole));
                        }

                        await _userManager.AddToRoleAsync(user, newRole);
                    }
                }

                return RedirectToAction("Details", new { id = user.Id });
            }
            catch
            {
                await LoadRolesAsync();
                return View(updatedUser);
            }
        }


        // GET: UserController/Delete/abc-123
        public async Task<ActionResult> Delete(string id)
        {
            User? user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return RedirectToAction("Index", "Game");
            }

            // Seul le propriétaire ou un admin peut supprimer
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user.Id != currentUserId && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Auth");
            }

            return View(user);
        }


        // POST: UserController/Delete/abc-123
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            try
            {
                User? user = await _userManager.FindByIdAsync(id);

                if (user == null)
                {
                    return RedirectToAction("Index", "Game");
                }

                // Sécurité : propriétaire ou admin uniquement
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (user.Id != currentUserId && !User.IsInRole("Admin"))
                {
                    return RedirectToAction("AccessDenied", "Auth");
                }

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    return View(user);
                }

                return RedirectToAction("Index", "Game");
            }
            catch
            {
                return RedirectToAction("Index", "Game");
            }
        }

    }
}
