using pokemonPocketTrackerBank.DTOs;
using pokemonPocketTrackerBank.Models;
using pokemonPocketTrackerBank.Properties;
using pokemonPocketTrackerBank.Validators;
using Microsoft.EntityFrameworkCore;

namespace pokemonPocketTrackerBank.Services
{
    public interface ISerieService
    {
        Task<SerieModel> CreateSerieAsync(SerieCreateDto dto);
        Task<SerieModel?> SearchSerieAsync(SerieSearchDto dto);
        Task<SerieModel?> GetSerieByIdAsync(int id);
        Task<IEnumerable<SerieModel?>?> GetAllSeriesAsync(SerieSearchDto? dto);
        Task<SerieModel> UpdateSerieAsync(int id, SerieUpdateDto dto);
        Task DeleteSerieAsync(int id);

        Task<bool> ExistsAsync(int id);


    }

    public class SerieService : ISerieService
    {
        private readonly AppDbContext _context;
        private readonly SerieValidator _validator;

        public SerieService(AppDbContext context, SerieValidator validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task<SerieModel> CreateSerieAsync(SerieCreateDto dto)
        {
            await _validator.ValidateCreateAsync(dto);

            var serie = new SerieModel { Name = dto.Name };
            _context.Series.Add(serie);
            await _context.SaveChangesAsync();

            return serie;
        }

        public async Task<SerieModel?> SearchSerieAsync(SerieSearchDto dto)
        {
            IQueryable<SerieModel> query = _context.Series;

            if (dto.Id.HasValue && dto.Id >= 0)
            {
                query = query.Where(s => s.Id == dto.Id);
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                query = query.Where(s => s.Name.ToLower() == dto.Name.ToLower());
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<SerieModel?> GetSerieByIdAsync(int id)
        {
            return await SearchSerieAsync(new SerieSearchDto { Id = id });
        }

        public async Task<IEnumerable<SerieModel?>?> GetAllSeriesAsync(SerieSearchDto? dto)
        {
            IQueryable<SerieModel> query = _context.Series;

            if (dto.Id.HasValue && dto.Id >= 0)
            {
                query = query.Where(s => s.Id == dto.Id);
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                query = query.Where(s => s.Name.ToLower().Contains(dto.Name.ToLower()));
            }

            return await query.ToListAsync();
        }


        public async Task<SerieModel> UpdateSerieAsync(int id, SerieUpdateDto dto)
        {
            var serie = await _context.Series.FindAsync(id);
            if (serie == null) throw new KeyNotFoundException("Série introuvable.");

            await _validator.ValidateUpdateAsync(id,dto);

            serie.Name = dto.Name;
            await _context.SaveChangesAsync();

            return serie;
        }

        public async Task DeleteSerieAsync(int id)
        {
            var serie = await _context.Series.FindAsync(id);
            if (serie == null) throw new KeyNotFoundException("Série introuvable.");

            _context.Series.Remove(serie);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Series.AnyAsync(s => s.Id == id);
        }
    }
}
