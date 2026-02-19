using Microsoft.AspNetCore.Mvc;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;
using Microsoft.EntityFrameworkCore;

namespace pokemonPocketTrackerBank.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class SeriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SeriesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Serie>>> GetSeries() => await _context.Series.ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Serie>> PostSerie(Serie serie)
        {
            _context.Series.Add(serie);
            await _context.SaveChangesAsync();
            return Ok(serie);
        }
    }
}

