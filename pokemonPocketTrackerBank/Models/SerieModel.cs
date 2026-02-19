using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pokemonPocketTrackerBank.Models
{
    [Table("Series")] // Définit le nom de la table en base de données
    public class SerieModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // One serie can contain multiple extensions
        public ICollection<ExtensionModel> Extensions { get; set; } = new List<ExtensionModel>();
    }
}
