using pokemonPocketTrackerBank.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pokemonPocketTrackerBank.Models
{
    [Table("cards")]
    public abstract class BaseCardModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int ExtensionId { get; set; }
        public ExtensionModel? Extension { get; set; }

        [Required]
        public Rarity Rarity { get; set; }

        public string? Illustration { get; set; }
    }
}
