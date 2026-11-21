
namespace AGPTUG.Data.Repositories.Implementations;

public class RolRepository : IRolRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RolRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<RolResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .AsNoTracking()
                .Select(rol => new RolResponseDto
                {
                    Id = rol.Id,
                    Nombre = rol.Nombre
                })
                .ToListAsync();
        });
    }
}
