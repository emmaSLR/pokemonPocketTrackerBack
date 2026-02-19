using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;
using pokemonPocketTrackerBank.Validators;
using static pokemonPocketTrackerBank.DTOs.ExtensionDTOs;
using static System.Net.Mime.MediaTypeNames;

namespace pokemonPocketTrackerBank.Services
{
    public interface IExtensionService
    {
        Task<ExtensionReadDto> CreateExtensionAsync(ExtensionCreateDto dto);
        //Task<ExtensionModel?> SearchExtensionAsync(ExtensionSearchDto dto);
        //Task<ExtensionModel?> GetExtensionByIdAsync(int id);
        Task<IEnumerable<ExtensionReadDto>> GetAllExtensionsAsync(ExtensionSearchDto? dto);
        Task<ExtensionReadDto> UpdateExtensionAsync(int id, ExtensionUpdateDto dto);
        Task DeleteExtensionAsync(int id);


    }

    public class ExtensionService : IExtensionService
    {
        private readonly AppDbContext _context;
        private readonly ExtensionValidator _validator;

        public ExtensionService(AppDbContext context, ExtensionValidator validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task<ExtensionReadDto> CreateExtensionAsync(ExtensionCreateDto dto)
        {
            await _validator.ValidateCreateAsync(dto);

            var extension = new ExtensionModel
            {
                Name = dto.Name,
                SerieId = dto.SerieId
            };

            _context.Extensions.Add(extension);
            await _context.SaveChangesAsync();

            return (await GetByIdInternalAsync(extension.Id))!;

        }

        //public async Task<ExtensionModel?> SearchExtensionAsync(ExtensionSearchDto dto)
        //{
        //    IQueryable<ExtensionModel> query = _context.Extensions;

        //    if (dto.Id.HasValue && dto.Id >= 0)
        //    {
        //        query = query.Where(s => s.Id == dto.Id);
        //    }

        //    if (!string.IsNullOrWhiteSpace(dto.Name))
        //    {
        //        query = query.Where(s => s.Name.ToLower() == dto.Name.ToLower());
        //    }

        //    return await query.FirstOrDefaultAsync();
        //}

        //public async Task<ExtensionModel?> GetExtensionByIdAsync(int id)
        //{
        //    return await SearchExtensionAsync(new ExtensionSearchDto { Id = id });
        //}

        public async Task<IEnumerable<ExtensionReadDto>> GetAllExtensionsAsync(ExtensionSearchDto? dto)
        {
            var query = _context.Extensions.AsQueryable();

            if (dto.Id.HasValue) query = query.Where(e => e.Id == dto.Id);
            if (dto.SerieId.HasValue) query = query.Where(e => e.SerieId == dto.SerieId);
            if (!string.IsNullOrWhiteSpace(dto.Name))
                query = query.Where(e => e.Name.ToLower().Contains(dto.Name.ToLower()));

            return await query.Select(e => new ExtensionReadDto
            {
                Id = e.Id,
                Name = e.Name,
                Serie = new SerieShortDto
                {
                    Id = e.Serie!.Id,
                    Name = e.Serie.Name
                }
            }).ToListAsync();
        }


        public async Task<ExtensionReadDto> UpdateExtensionAsync(int id, ExtensionUpdateDto dto)
        {
            var ext = await _context.Extensions.FindAsync(id);
            if (ext == null) throw new KeyNotFoundException();

            await _validator.ValidateUpdateAsync(id, dto);
            
            if (!string.IsNullOrWhiteSpace(dto.Name)) ext.Name = dto.Name;
            if (dto.SerieId.HasValue) ext.SerieId = (int)dto.SerieId;

            await _context.SaveChangesAsync();
            return (await GetByIdInternalAsync(ext.Id))!;
        }

        public async Task DeleteExtensionAsync(int id)
        {
            var ext = await _context.Extensions.FindAsync(id);
            if (ext == null) throw new KeyNotFoundException();

            // Règle métier : On ne supprime pas si des cartes existent (à ajouter plus tard)
            _context.Extensions.Remove(ext);
            await _context.SaveChangesAsync();
        }

        private async Task<ExtensionReadDto?> GetByIdInternalAsync(int id)
        {
            return await _context.Extensions
                .Where(e => e.Id == id)
                .Select(e => new ExtensionReadDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Serie = new SerieShortDto
                    {
                        Id = e.Serie!.Id,
                        Name = e.Serie.Name
                    }
                }).FirstOrDefaultAsync();
        }
    }
}
