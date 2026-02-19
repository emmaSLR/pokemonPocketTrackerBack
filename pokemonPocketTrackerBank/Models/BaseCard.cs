using System.ComponentModel.DataAnnotations;

namespace pokemonPocketTrackerBank.Models
{
    public abstract class BaseCard
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int ExtensionId { get; set; }
        public Extension? Extension { get; set; }

        [Required]
        public string Rarity { get; set; } = string.Empty;

        public string? Illustration { get; set; }
    }
}
