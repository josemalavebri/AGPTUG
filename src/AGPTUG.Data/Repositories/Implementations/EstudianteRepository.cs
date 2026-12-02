
namespace AGPTUG.Data.Repositories.Implementations;

public class EstudianteRepository : IEstudianteRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public EstudianteRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Activo)
                .Select(e => new EstudianteListResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Cedula,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Correo = e.Correo,
                    Telefono = e.Telefono,
                    Activo = e.Activo
                })
                .ToListAsync());
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Id == id && e.Activo)
                .Select(e => new EstudianteDetailResponseDto
                {
                    Id = e.Id,
                    Cedula = e.Cedula,
                    Nombres = e.Nombres,
                    Apellidos = e.Apellidos,
                    Correo = e.Correo,
                    Telefono = e.Telefono,
                    Activo = e.Activo,
                    Propuestas = e.PropuestasComoEstudiante1
                        .Concat(e.PropuestasComoEstudiante2)
                        .Select(p => new EstudiantePropuestaResponseDto
                        {
                            Id = p.Id,
                            Titulo = p.Titulo
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync());
    }

    public async Task<EstudianteResponseDto> CreateAsync(
        EstudianteCreateRequestDto request)
    {
        var estudiante = new Estudiante
        {
            Cedula = request.Cedula,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Correo = request.Correo,
            Telefono = request.Telefono,
            Activo = true
        };

        _context.Estudiantes.Add(estudiante);

        await _persistenceService.SaveChangesAsync();

        return new EstudianteResponseDto
        {
            Id = estudiante.Id,
            Nombres = estudiante.Nombres,
            Apellidos = estudiante.Apellidos,
            Cedula = estudiante.Cedula,
            Correo = estudiante.Correo,
            Activo = estudiante.Activo
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante = await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.Id == id && e.Activo));

        if (estudiante is null)
            return false;

        estudiante.Cedula = request.Cedula;
        estudiante.Nombres = request.Nombres;
        estudiante.Apellidos = request.Apellidos;
        estudiante.Correo = request.Correo;
        estudiante.Telefono = request.Telefono;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var estudiante = await _persistenceService.ExecuteAsync(async () =>
            await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.Id == id && e.Activo));

        if (estudiante is null)
            return false;

        estudiante.Activo = false;

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
