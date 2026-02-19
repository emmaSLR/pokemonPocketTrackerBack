using Microsoft.AspNetCore.Mvc;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;
using Microsoft.EntityFrameworkCore;

namespace pokemonPocketTrackerBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CardsController(AppDbContext context) => _context = context;

        // GET: api/cards
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BaseCard>>> GetCards()
            => await _context.Cards.Include(c => c.Extension).ToListAsync();

        // POST: api/cards/pokemon
        [HttpPost("pokemon")]
        public async Task<ActionResult<PokemonCard>> PostPokemon(PokemonCard card)
        {
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCards), new { id = card.Id }, card);
        }

        // POST: api/cards/trainer
        [HttpPost("trainer")]
        public async Task<ActionResult<TrainerCard>> PostTrainer(TrainerCard card)
        {
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCards), new { id = card.Id }, card);
        }

        // DELETE: api/cards/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCard(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    
    }
}
