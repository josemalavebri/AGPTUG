namespace AGPTUG.Data.Repositories.Implementations;

public class AsignacionRepository : IAsignacionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public AsignacionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<AsignacionListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Asignaciones
                .AsNoTracking()
                .Select(a => new AsignacionListResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,
                    TituloPropuesta = a.Propuesta.Titulo,
                    UsuarioId = a.UsuarioId,
                    Revisor = a.Usuario.Nombres + " " + a.Usuario.Apellidos,
                    EstadoRevisionId = a.Revision.EstadoRevisionId,
                    EstadoRevision = a.Revision.EstadoRevision.Nombre,
                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre
                })
                .ToListAsync());
    }


    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new AsignacionDetailResponseDto
                {
                    Id = a.Id,

                    Propuesta = new AsignacionPropuestaResponseDto
                    {
                        Id = a.Propuesta.Id,
                        Titulo = a.Propuesta.Titulo
                    },

                    Usuario = new AsignacionUsuarioResponseDto
                    {
                        Id = a.Usuario.Id,
                        Nombres = a.Usuario.Nombres,
                        Apellidos = a.Usuario.Apellidos,
                        Correo = a.Usuario.Correo
                    },

                    Revision = new AsignacionRevisionResponseDto
                    {
                        EstadoRevisionId = a.Revision.EstadoRevisionId,
                        EstadoRevision = a.Revision.EstadoRevision.Nombre,
                        Observacion = a.Revision.Observacion
                    }
                })
                .FirstOrDefaultAsync());
    }

    public async Task<AsignacionResponseDto> CreateAsync(
        AsignacionCreateRequestDto request)
    {
        var asignacion = new Asignacion
        {
            PropuestaId = request.PropuestaId,
            UsuarioId = request.UsuarioId,
            EstadoAsignacionId = 2,

            Revision = new Revision
            {
                EstadoRevisionId = 1
            }


        };

        _context.Asignaciones.Add(asignacion);

        await _persistenceService.SaveChangesAsync();

        return new AsignacionResponseDto
        {
            Id = asignacion.Id,
            PropuestaId = asignacion.PropuestaId,
            UsuarioId = asignacion.UsuarioId
        };
    }
}
