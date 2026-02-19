using pokemonPocketTrackerBank.Models.Enums;

namespace pokemonPocketTrackerBank.Models
{
    public class PokemonCardModel : BaseCardModel
    {
        public int HP { get; set; }
        public EnergyType EnergyType { get; set; } 
        public int Level { get; set; }
    }
}
