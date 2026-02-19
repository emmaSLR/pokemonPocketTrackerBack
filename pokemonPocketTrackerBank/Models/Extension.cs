using System.ComponentModel.DataAnnotations;

namespace pokemonPocketTrackerBank.Models
{
    public class Extension
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // Relation : Une extension appartient à une série
        public int SerieId { get; set; }
        public Serie? Serie { get; set; }

        // Relation : Une extension contient plusieurs cartes
        public List<BaseCard> Cards { get; set; } = new();
    }
}
