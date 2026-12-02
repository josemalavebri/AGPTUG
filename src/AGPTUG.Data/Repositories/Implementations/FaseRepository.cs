
namespace AGPTUG.Data.Repositories.Implementations;

public class FaseRepository : IFaseRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public FaseRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<FaseListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Fases
                .AsNoTracking()
                .Select(f => new FaseListResponseDto
                {
                    Id = f.Id,
                    Nombre = f.Nombre
                })
                .ToListAsync());
    }
}
