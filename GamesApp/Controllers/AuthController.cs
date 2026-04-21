using GamesApp.Models.AuthModels;
using GamesApp.Models.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GamesApp.Controllers
{
        // SERVICES IDENTITY :
        // UserManager : Gestion des comptes utilisateurs (création, modification, suppression)
        // SignInManager : Gestion de l'authentification (connexion, déconnexion, cookies)
    public class AuthController(UserManager<User> _userManager,SignInManager<User> _signInManager) : Controller
    {


        // ================== INSCRIPTION ==================
        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterRequest());
        }


        // POST: /Account/Register
        [HttpPost]
        // Cette data annotation permet de 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            // Vérification de la validité des données du formulaire
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // CRÉATION DU COMPTE UTILISATEUR
            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                Prenom = model.Prenom,
                Nom = model.Nom,
                CreatedAt = DateTime.UtcNow
            };

            // CreateAsync : Crée le compte avec hachage automatique du mot de passe
            // ⚠️ Le mot de passe n'est JAMAIS stocké en clair (sécurité)
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // CONNEXION AUTOMATIQUE après inscription
                // isPersistent: false → Cookie de session (expire à la fermeture du navigateur)
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Game");
            }

            return View(model);
        }

        // ================== CONNEXION ==================
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // returnUrl : URL vers laquelle rediriger après connexion
            // Utilisé par [Authorize] pour retourner à la page protégée
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginRequest());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // AUTHENTIFICATION :
            // PasswordSignInAsync : Vérifie email + mot de passe
            // lockoutOnFailure: true → Bloque le compte après 5 échecs (protection brute-force)
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,        // Cookie persistant si coché
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // CONNEXION RÉUSSIE : Crée un cookie d'authentification
                return RedirectToAction("Index","Game");
            }

            if (result.IsLockedOut)
            {
                // Compte temporairement verrouillé (trop de tentatives échouées)
                ModelState.AddModelError(string.Empty, "Compte verrouillé. Réessayez plus tard.");
                return View(model);
            }

            // Identifiants incorrects
            ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            return View(model);
        }

        // ================== DÉCONNEXION ==================

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // SignOutAsync : Supprime le cookie d'authentification
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Game");
        }

        // ================== ACCÈS REFUSÉ ==================

        /// <summary>
        /// Page affichée quand l'utilisateur n'a pas les droits d'accès
        /// GET: /Account/AccessDenied
        /// </summary>
        [HttpGet]
        public IActionResult AccessDenied() => View();

    }
}
