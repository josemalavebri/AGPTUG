
namespace AGPTUG.Data.Repositories.Implementations;

public class LineaRepository : ILineaRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public LineaRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<LineaListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Lineas
                .AsNoTracking()
                .Select(l => new LineaListResponseDto
                {
                    Id = l.Id,
                    Nombre = l.Nombre
                })
                .ToListAsync());
    }
}
