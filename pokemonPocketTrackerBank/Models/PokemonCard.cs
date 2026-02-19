using pokemonPocketTrackerBank.Models.Enums;

namespace pokemonPocketTrackerBank.Models
{
    public class PokemonCard : BaseCard
    {
        public int HP { get; set; }
        public EnergyType EnergyType { get; set; } 
        public int Level { get; set; }
    }
}
