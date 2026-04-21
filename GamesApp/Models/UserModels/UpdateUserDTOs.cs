using System.ComponentModel.DataAnnotations;

namespace GamesApp.Models.UserModels
{
    public class UpdateUserDTOs
    {
        public string Id { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Role is optional in the edit profile form (only admins should change roles via a specific UI)
        public string Role { get; set; } = string.Empty;
    }
}
