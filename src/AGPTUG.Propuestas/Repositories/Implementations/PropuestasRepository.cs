namespace AGPTUG.Propuestas.Repositories.Implementations;

public class PropuestasRepository : IPropuestasRepository
{
    private readonly PropuestasHistoricasDbContext _context;

    public PropuestasRepository(PropuestasHistoricasDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<PropuestaHistoricaDto>> GetAllAsync(
        int page,
        int pageSize)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var query = _context.PropuestasHistoricas
            .AsNoTracking()
            .OrderBy(p => p.Id);

        var totalRecords = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PropuestaHistoricaDto
            {
                Id = p.Id,
                Carrera = p.Carrera,
                Numero = p.Numero,
                CodigoInventario = p.CodigoInventario,
                FechaIngresoBiblioteca = p.FechaIngresoBiblioteca,
                Ejemplares = p.Ejemplares,
                Titulo = p.Titulo,
                Autores = p.Autores,
                Tutor = p.Tutor,
                AnioPublicacion = p.AnioPublicacion,
                Cd = p.Cd,
                EstadoRepositorio = p.EstadoRepositorio,
                Url = p.Url,
                Estudiantes = p.Estudiantes,
                Estado = p.Estado
            })
            .ToListAsync();

        return new PagedResult<PropuestaHistoricaDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize)
        };
    }

    public async Task<PropuestaHistoricaDto?> GetByIdAsync(int id)
    {
        return await _context.PropuestasHistoricas
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PropuestaHistoricaDto
            {
                Id = p.Id,
                Carrera = p.Carrera,
                Numero = p.Numero,
                CodigoInventario = p.CodigoInventario,
                FechaIngresoBiblioteca = p.FechaIngresoBiblioteca,
                Ejemplares = p.Ejemplares,
                Titulo = p.Titulo,
                Autores = p.Autores,
                Tutor = p.Tutor,
                AnioPublicacion = p.AnioPublicacion,
                Cd = p.Cd,
                EstadoRepositorio = p.EstadoRepositorio,
                Url = p.Url,
                Estudiantes = p.Estudiantes,
                Estado = p.Estado
            })
            .FirstOrDefaultAsync();
    }
}
