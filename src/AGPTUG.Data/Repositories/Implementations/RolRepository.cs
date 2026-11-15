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

    public async Task<List<RolListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .AsNoTracking()
                .Select(rol => new RolListResponseDto
                {
                    Id = rol.Id,
                    Nombre = rol.Nombre
                })
                .ToListAsync();
        });
    }

    public async Task<RolByIdResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .AsNoTracking()
                .Where(rol => rol.Id == id)
                .Select(rol => new RolByIdResponseDto
                {
                    Id = rol.Id,
                    Nombre = rol.Nombre
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<RolResponseDto> CreateAsync(
        RolCreateRequestDto request)
    {
        var rol = new Rol
        {
            Nombre = request.Nombre
        };

        _context.Roles.Add(rol);

        await _persistenceService.SaveChangesAsync();

        return new RolResponseDto
        {
            Id = rol.Id,
            Nombre = rol.Nombre
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        RolUpdateRequestDto request)
    {
        var rol = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .FirstOrDefaultAsync(rol => rol.Id == id);
        });

        if (rol is null)
            return false;

        rol.Nombre = request.Nombre;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rol = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .FirstOrDefaultAsync(rol => rol.Id == id);
        });

        if (rol is null)
            return false;

        _context.Roles.Remove(rol);

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}