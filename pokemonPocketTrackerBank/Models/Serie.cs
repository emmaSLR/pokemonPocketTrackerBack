using System.ComponentModel.DataAnnotations;

namespace pokemonPocketTrackerBank.Models
{
    public class Serie
    {
        public int Id { get; set; }

        [Required]
        public string SerieName { get; set; } = string.Empty;

        // Relation : Une série contient plusieurs extensions
        public List<Extension> Extensions { get; set; } = new();
    }
}
