using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pokemonPocketTrackerBank.Models
{
    //name in api
    [Table("players")]
    public class PlayerModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<PlayerCardModel> Inventory { get; set; } = new();
    }
}
