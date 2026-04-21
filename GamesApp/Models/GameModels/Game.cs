using GamesApp.Models.UserModels;

namespace GamesApp.Models.GameModels
{
    public class Game
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Editor { get; set; }

        public DateTime CreatedAt { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        // relation vers User (clé étrangère Identity = string)
        public string? UserId { get; set; }
        public User? User { get; set; }
    }
}
