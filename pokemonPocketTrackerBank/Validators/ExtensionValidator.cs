using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Properties;
using pokemonPocketTrackerBank.Services;
using static pokemonPocketTrackerBank.DTOs.ExtensionDTOs;

namespace pokemonPocketTrackerBank.Validators
{
    public class ExtensionValidator
    {
        private readonly AppDbContext _context;
        private readonly ISerieService _serieService;

        public ExtensionValidator(AppDbContext context, ISerieService serieService)
        {
            _context = context;
            _serieService = serieService;
        }

        public async Task ValidateCreateAsync(ExtensionCreateDto dto)
        {
            CheckEmptyName(dto.Name);
            await CheckDuplicateNameAsync(dto.Name);
            await CheckSerieExistsAsync(dto.SerieId);
        }

        public async Task ValidateUpdateAsync(int id, ExtensionUpdateDto dto)
        {
            CheckEmptyName(dto.Name);
            if(!string.IsNullOrWhiteSpace(dto.Name)) await CheckDuplicateNameAsync(dto.Name);
            if(dto.SerieId.HasValue) await CheckSerieExistsAsync((int)dto.SerieId);
        }

        //TODO
        //public async Task ValidateCardAddAsync(int id, ExtensionUpdateDto dto)
        //{
        //    CheckEmptyName(dto.Name);
        //    await CheckDuplicateNameAsync(dto.Name);
        //}

        //public async Task ValidateDeleteAddAsync(int id, ExtensionUpdateDto dto)
        //{
        //    CheckEmptyName(dto.Name);
        //    await CheckDuplicateNameAsync(dto.Name);
        //}


        private void CheckEmptyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Le nom ne peut pas être vide.");
        }

        private async Task CheckDuplicateNameAsync(string name)
        {
            bool exists = await _context.Extensions.AnyAsync(s => s.Name.ToLower() == name.ToLower());
            if (exists)
                throw new ArgumentException($"L'extension '{name}' existe déjà.");
        }

        private async Task CheckSerieExistsAsync(int serieId)
        {
            bool serieExists = await _serieService.ExistsAsync(serieId);
            if (!serieExists)
            {
                throw new ArgumentException($"Action impossible : La série avec l'ID {serieId} n'existe pas.");
            }
        }

        //TODO
        //public async Task ValidateDeleteAsync(int id)
        //{
        //    var hasCards = await _context.Extensions.AnyAsync(e => e.SerieId == id);
        //    if (hasExtensions)
        //        throw new InvalidOperationException("Suppression impossible : des extensions sont liées.");
        //}
    }
}
