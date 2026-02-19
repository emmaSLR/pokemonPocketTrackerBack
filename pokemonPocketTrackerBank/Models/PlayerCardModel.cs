using System.ComponentModel.DataAnnotations.Schema;

namespace pokemonPocketTrackerBank.Models
{
    [Table("playerCards")]
    public class PlayerCardModel
    {
        public int PlayerId { get; set; }
        public PlayerModel? Player { get; set; }

        public int CardId { get; set; }
        public BaseCardModel? Card { get; set; }

        public int OwnedCount { get; set; }  
        public int WantedCount { get; set; }
        public bool IsFavorite { get; set; }
    }
}
