using Microsoft.AspNetCore.Mvc;
using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Services;
using static pokemonPocketTrackerBank.DTOs.ExtensionDTOs;

namespace pokemonPocketTrackerBank.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ExtensionsController : ControllerBase
    {
        private readonly IExtensionService _ExtensionService;

        public ExtensionsController(IExtensionService ExtensionService)
        {
            _ExtensionService = ExtensionService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExtensionCreateDto dto)
        {
            try
            {
                var result = await _ExtensionService.CreateExtensionAsync(dto);
                return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //[HttpGet("{id}")]
        //public async Task<ActionResult<ExtensionModel>> GetById(int id)
        //{
        //    // On appelle notre service
        //    var Extension = await _ExtensionService.GetExtensionByIdAsync(id);

        //    if (Extension == null)
        //    {
        //        return NotFound(new { message = $"Aucune extension trouvée avec l'ID {id}." });
        //    }

        //    return Ok(Extension);
        //}

        [HttpGet]
        public async Task<ActionResult<ExtensionModel>> GetAll([FromQuery] ExtensionSearchDto? dto)
        {
            var Extension = await _ExtensionService.GetAllExtensionsAsync(dto);

            if (Extension == null)
            {
                return NotFound(new { message = $"Aucune extension trouvée." });
            }

            return Ok(Extension);
        }

        //[HttpPost("search")] // Utiliser POST pour pouvoir envoyer le JSON de recherche
        //public async Task<ActionResult<ExtensionModel>> SearchExtension([FromBody] ExtensionSearchDto dto)
        //{
        //    var Extension = await _ExtensionService.SearchExtensionAsync(dto);

        //    if (Extension == null)
        //    {
        //        return NotFound(new { message = "Aucune extension trouvée avec ces critères." });
        //    }

        //    return Ok(Extension);
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExtensionUpdateDto dto)
        {
            try
            {
                var result = await _ExtensionService.UpdateExtensionAsync(id, dto);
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
                await _ExtensionService.DeleteExtensionAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }
    }
}

