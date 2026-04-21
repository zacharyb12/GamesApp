using System.ComponentModel.DataAnnotations;

namespace GamesApp.Models.AuthModels
{
    public class LoginRequest
    {
        [Required]
        //[EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Se souvenir de moi")]
        public bool RememberMe { get; set; }
    }
}
