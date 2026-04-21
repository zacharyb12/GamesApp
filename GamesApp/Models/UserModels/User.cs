using Microsoft.AspNetCore.Identity;
using System.Reflection.Metadata;

namespace GamesApp.Models.UserModels
{
    public class User : IdentityUser
    {
        public string Prenom { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<GameModels.Game> MyGames { get; set; } = new();
    }
}
