using Microsoft.AspNetCore.Mvc;
using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Services;

namespace pokemonPocketTrackerBank.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class SeriesController : ControllerBase
    {
        private readonly ISerieService _serieService;

        public SeriesController(ISerieService serieService)
        {
            _serieService = serieService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SerieCreateDto dto)
        {
            try
            {
                var result = await _serieService.CreateSerieAsync(dto);
                return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SerieModel>> GetById(int id)
        {
            // On appelle notre service
            var serie = await _serieService.GetSerieByIdAsync(id);

            if (serie == null)
            {
                return NotFound(new { message = $"Aucune série trouvée avec l'ID {id}." });
            }

            return Ok(serie);
        }

        [HttpGet]
        public async Task<ActionResult<SerieModel>> GetAll([FromQuery] SerieSearchDto? dto)
        {
            // On appelle notre service
            var serie = await _serieService.GetAllSeriesAsync(dto);

            if (serie == null)
            {
                return NotFound(new { message = $"Aucune série trouvée." });
            }

            return Ok(serie);
        }

        [HttpPost("search")] // Utiliser POST pour pouvoir envoyer le JSON de recherche
        public async Task<ActionResult<SerieModel>> SearchSerie([FromBody] SerieSearchDto dto)
        {
            var serie = await _serieService.SearchSerieAsync(dto);

            if (serie == null)
            {
                return NotFound(new { message = "Aucune série trouvée avec ces critères." });
            }

            return Ok(serie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SerieUpdateDto dto)
        {
            try
            {
                var result = await _serieService.UpdateSerieAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _serieService.DeleteSerieAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }
    }
}

