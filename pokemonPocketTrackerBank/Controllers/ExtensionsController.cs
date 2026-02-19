using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;

namespace pokemonPocketTrackerBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExtensionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ExtensionsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Extension>>> GetExtensions()
            => await _context.Extensions.Include(e => e.Serie).ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Extension>> PostExtension(Extension extension)
        {
            // Vérifie si la série existe
            var serieExists = await _context.Series.AnyAsync(s => s.Id == extension.SerieId);
            if (!serieExists) return BadRequest("La série spécifiée n'existe pas.");

            _context.Extensions.Add(extension);
            await _context.SaveChangesAsync();
            return Ok(extension);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExtension(int id)
        {
            var ext = await _context.Extensions.FindAsync(id);
            if (ext == null) return NotFound();
            _context.Extensions.Remove(ext);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
