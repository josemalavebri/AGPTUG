
namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

public class CiclosAcademicosRepository : ICiclosAcademicosRepository
{
    private const int EstadoCicloVigenteId = 1;

    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public CiclosAcademicosRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<CicloAcademicoListResponseDto>> GetAllAsync(
        CicloAcademicoQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var consulta = _context.CiclosAcademicos
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Nombre))
            {
                consulta = consulta.Where(c =>
                    c.Nombre.Contains(query.Nombre));
            }

            if (query.EstadoCicloId.HasValue)
            {
                consulta = consulta.Where(c =>
                    c.EstadoCicloId == query.EstadoCicloId.Value);
            }

            if (query.FechaInicioDesde.HasValue)
            {
                consulta = consulta.Where(c =>
                    c.FechaInicio >= query.FechaInicioDesde.Value);
            }

            if (query.FechaInicioHasta.HasValue)
            {
                consulta = consulta.Where(c =>
                    c.FechaInicio <= query.FechaInicioHasta.Value);
            }

            return await consulta
                .OrderByDirection(query.Orden, c => c.FechaInicio, c => c.Id)
                .Select(c => new CicloAcademicoListResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    EstadoCiclo = c.EstadoCiclo.Nombre
                })
                .ToListAsync();
        });
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.CiclosAcademicos
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CicloAcademicoDetailResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    Estado = new EstadoCicloResponseDto
                    {
                        Id = c.EstadoCiclo.Id,
                        Nombre = c.EstadoCiclo.Nombre
                    }
                })
                .FirstOrDefaultAsync());
    }

    public async Task<CicloAcademicoDetailResponseDto?> GetVigenteAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.CiclosAcademicos
                .AsNoTracking()
                .Where(c => c.EstadoCicloId == EstadoCicloVigenteId)
                .Select(c => new CicloAcademicoDetailResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    Estado = new EstadoCicloResponseDto
                    {
                        Id = c.EstadoCiclo.Id,
                        Nombre = c.EstadoCiclo.Nombre
                    }
                })
                .FirstOrDefaultAsync());
    }

    public async Task<List<EstadoCicloResponseDto>> GetEstadosAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.EstadosCiclo
                .AsNoTracking()
                .OrderBy(e => e.Id)
                .Select(e => new EstadoCicloResponseDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre
                })
                .ToListAsync());
    }

    public async Task CreateAsync(CicloAcademicoCreateRequestDto request)
    {
        var ciclo = new CicloAcademico
        {
            Nombre = request.Nombre,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            EstadoCicloId = request.EstadoCicloId
        };

        _context.CiclosAcademicos.Add(ciclo);

        await _persistenceService.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
        var ciclo = await _context.CiclosAcademicos
            .FirstOrDefaultAsync(c => c.Id == id);

        if (ciclo is null)
            return false;

        ciclo.Nombre = request.Nombre;
        ciclo.FechaInicio = request.FechaInicio;
        ciclo.FechaFin = request.FechaFin;
        ciclo.EstadoCicloId = request.EstadoCicloId;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.CiclosAcademicos
                .AnyAsync(c => c.Id == id));
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ciclo = await _context.CiclosAcademicos
            .FirstOrDefaultAsync(c => c.Id == id);

        if (ciclo is null)
            return false;

        _context.CiclosAcademicos.Remove(ciclo);

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
