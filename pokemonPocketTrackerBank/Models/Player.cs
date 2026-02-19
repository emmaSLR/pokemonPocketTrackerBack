using System.ComponentModel.DataAnnotations;

namespace pokemonPocketTrackerBank.Models
{
    public class Player
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<PlayerCard> Inventory { get; set; } = new();
    }
}
