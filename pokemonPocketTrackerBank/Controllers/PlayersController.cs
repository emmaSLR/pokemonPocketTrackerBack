using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;

namespace pokemonPocketTrackerBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PlayersController(AppDbContext context) => _context = context;

        // Créer un joueur
        [HttpPost]
        public async Task<ActionResult<Player>> PostPlayer(Player player)
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return Ok(player);
        }

        // Ajouter une carte à l'inventaire d'un joueur (ou modifier les quantités)
        [HttpPost("{playerId}/add-card/{cardId}")]
        public async Task<IActionResult> AddCardToPlayer(int playerId, int cardId, int owned, int wanted, bool favorite)
        {
            var playerCard = await _context.PlayerCards
                .FirstOrDefaultAsync(pc => pc.PlayerId == playerId && pc.CardId == cardId);

            if (playerCard == null)
            {
                playerCard = new PlayerCard
                {
                    PlayerId = playerId,
                    CardId = cardId,
                    OwnedCount = owned,
                    WantedCount = wanted,
                    IsFavorite = favorite
                };
                _context.PlayerCards.Add(playerCard);
            }
            else
            {
                playerCard.OwnedCount = owned;
                playerCard.WantedCount = wanted;
                playerCard.IsFavorite = favorite;
            }

            await _context.SaveChangesAsync();
            return Ok("Inventaire mis à jour.");
        }

        // Voir l'inventaire complet d'un joueur
        [HttpGet("{playerId}/inventory")]
        public async Task<IActionResult> GetInventory(int playerId)
        {
            var inventory = await _context.PlayerCards
                .Where(pc => pc.PlayerId == playerId)
                .Include(pc => pc.Card)
                .ToListAsync();

            return Ok(inventory);
        }
    }
}
