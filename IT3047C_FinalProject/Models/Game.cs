
using System.ComponentModel.DataAnnotations;

namespace IT3047C_FinalProject.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public string Genre { get; set; } = "";

        public string Platform { get; set; } = "";

        public int ReleaseYear { get; set; }
    }
}

