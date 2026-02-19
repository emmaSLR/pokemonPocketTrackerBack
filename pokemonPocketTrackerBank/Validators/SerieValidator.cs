using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Properties;
using Microsoft.EntityFrameworkCore;

namespace pokemonPocketTrackerBank.Validators
{
    public class SerieValidator
    {
        private readonly AppDbContext _context;

        public SerieValidator(AppDbContext context)
        {
            _context = context;
        }

        public async Task ValidateCreateAsync(SerieCreateDto dto)
        {
            CheckEmptyName(dto.Name);
            await CheckDuplicateNameAsync(dto.Name);
        }

        public async Task ValidateUpdateAsync(int id, SerieUpdateDto dto)
        {
            CheckEmptyName(dto.Name);
            await CheckDuplicateNameAsync(dto.Name);
        }


        private void CheckEmptyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Le nom ne peut pas être vide.");
        }

        private async Task CheckDuplicateNameAsync(string name)
        {
            bool exists = await _context.Series.AnyAsync(s => s.Name.ToLower() == name.ToLower());
            if (exists)
                throw new ArgumentException($"La série '{name}' existe déjà.");
        }

        

        //public async Task ValidateDeleteAsync(int id)
        //{
        //    var hasExtensions = await _context.Extensions.AnyAsync(e => e.SerieId == id);
        //    if (hasExtensions)
        //        throw new InvalidOperationException("Suppression impossible : des extensions sont liées.");
        //}
    }
}
