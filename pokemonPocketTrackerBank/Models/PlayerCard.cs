namespace pokemonPocketTrackerBank.Models
{
    public class PlayerCard
    {
        public int PlayerId { get; set; }
        public Player? Player { get; set; }

        public int CardId { get; set; }
        public BaseCard? Card { get; set; }

        public int OwnedCount { get; set; }  
        public int WantedCount { get; set; }
        public bool IsFavorite { get; set; }
    }
}
