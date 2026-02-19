using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pokemonPocketTrackerBank.Models
{
    [Table("extensions")]
    public class ExtensionModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int SerieId { get; set; }
        [ForeignKey("SerieId")]
        public SerieModel? Serie { get; set; }

        
        public List<BaseCardModel> Cards { get; set; } = new();
    }
}
