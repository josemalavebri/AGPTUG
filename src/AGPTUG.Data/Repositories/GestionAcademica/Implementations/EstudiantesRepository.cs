namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

public class EstudiantesRepository : IEstudiantesRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public EstudiantesRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync(
        EstudianteQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var consulta = _context.Estudiantes
                .AsNoTracking()
                .AsQueryable();

            if (query.Activo.HasValue)
            {
                consulta = consulta.Where(e =>
                    e.Activo == query.Activo.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Buscar))
            {
                var termino = query.Buscar.Trim();

                consulta = consulta.Where(e =>
                    e.Cedula.Contains(termino) ||
                    e.Nombres.Contains(termino) ||
                    e.Apellidos.Contains(termino) ||
                    e.Correo.Contains(termino) ||
                    e.Carrera.Nombre.Contains(termino));
            }

            return await consulta
                .OrderBy(e => e.Apellidos)
                .ThenBy(e => e.Nombres)
                .Select(e => new EstudianteListResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Cedula,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Telefono = e.Telefono ?? string.Empty,
                    Correo = e.Correo,
                    CarreraId = e.CarreraId,
                    Carrera = e.Carrera.Nombre,
                    Activo = e.Activo
                })
                .ToListAsync();
        });
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EstudianteDetailResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Cedula,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Correo = e.Correo,
                    Telefono = e.Telefono,
                    CarreraId = e.CarreraId,
                    Carrera = e.Carrera.Nombre,
                    Activo = e.Activo
                })
                .FirstOrDefaultAsync());
    }

    public async Task<EstudianteResponseDto?> GetByCedulaAsync(
        string cedula)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Cedula == cedula)
                .Select(e => new EstudianteResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Cedula,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Correo = e.Correo,
                    CarreraId = e.CarreraId,
                    Carrera = e.Carrera.Nombre
                })
                .FirstOrDefaultAsync());
    }

    public async Task<EstudianteResponseDto?> CreateAsync(EstudianteCreateRequestDto request)
    {
        var estudiante = new Estudiante
        {
            Cedula = request.Cedula,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Correo = request.Correo,
            Telefono = request.Telefono,
            CarreraId = request.CarreraId,
            Activo = true
        };

        _context.Estudiantes.Add(estudiante);

        await _persistenceService.SaveChangesAsync();

        return new EstudianteResponseDto
        {
            Id = estudiante.Id,
            Cedula = estudiante.Cedula,
            Nombres = estudiante.Nombres,
            Apellidos = estudiante.Apellidos,
            Correo = estudiante.Correo,
            Telefono = estudiante.Telefono,
            CarreraId = estudiante.CarreraId
        };
    }

    public async Task<EstudianteResponseDto?> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estudiante is null)
            return null;

        estudiante.Nombres = request.Nombres;
        estudiante.Apellidos = request.Apellidos;
        estudiante.Correo = request.Correo;
        estudiante.Telefono = request.Telefono;
        estudiante.Cedula = request.Cedula;
        estudiante.CarreraId = request.CarreraId;
        estudiante.Activo = request.Activo;

        await _persistenceService.SaveChangesAsync();

        return new EstudianteResponseDto
        {
            Id = estudiante.Id,
            Cedula = estudiante.Cedula,
            Nombres = estudiante.Nombres,
            Apellidos = estudiante.Apellidos,
            Correo = estudiante.Correo,
            Telefono = estudiante.Telefono,
            CarreraId = estudiante.CarreraId
        };
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Estudiantes
                .AnyAsync(e => e.Id == id));
    }

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.Estudiantes
                .AnyAsync(e => e.Cedula == cedula));
    }

    public async Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.ParticipacionesPropuestas.AnyAsync(p =>
                p.EstudianteId == estudianteId &&
                p.CicloAcademicoId == cicloAcademicoId));
    }
}