
namespace AGPTUG.Data.Repositories.GestionAcademica.Implementations;

public class PilotosRepository : IPilotosRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PilotosRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    // =========================================================
    // CONSULTAS PRINCIPALES
    // =========================================================

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloVigenteId = await GetCicloVigenteIdAsync();

            var ciclos = await _context.CiclosAcademicos
                .AsNoTracking()
                .OrderBy(c => c.FechaInicio)
                .ThenBy(c => c.Id)
                .Select(c => new { c.Id, c.FechaInicio })
                .ToListAsync();

            var pilotosQuery = _context.Propuestas
                .AsNoTracking()
                .Where(p => p.EsPiloto);

            // Búsqueda opcional
            pilotosQuery = AplicarBusqueda(pilotosQuery, query);
            var pilotos = await pilotosQuery
                .OrderByDirection(query.Orden, p => p.FechaRegistro, p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    Titulo = p.Versiones.Where(v => v.EsActual)
                        .Select(v => v.Titulo).FirstOrDefault() ?? string.Empty,
                    CicloInicioId = p.CicloAcademicoId,
                    CicloInicio = p.CicloAcademico.Nombre,
                    FechaInicioCiclo = p.CicloAcademico.FechaInicio,
                    FechaCreacion = p.FechaRegistro,
                    p.Activo,
                    TotalPropuestasRelacionadas =
                        p.PropuestasDerivadas.Count()
                })
                .ToListAsync();

            return pilotos
                .Select(p =>
                {
                    var ciclosVigencia = ciclos
                        .Where(c => c.FechaInicio >= p.FechaInicioCiclo)
                        .Take(3)
                        .Select(c => c.Id)
                        .ToList();

                    return new PilotoListResponseDto
                    {
                        Id = p.Id,
                        Titulo = p.Titulo,
                        CicloInicioId = p.CicloInicioId,
                        CicloInicio = p.CicloInicio,
                        FechaCreacion = p.FechaCreacion,
                        Activo = p.Activo,

                        EstadoVigencia = CalcularEstadoVigencia(
                            cicloVigenteId,
                            ciclosVigencia),

                        TotalPropuestasRelacionadas =
                            p.TotalPropuestasRelacionadas
                    };
                })
                .ToList();
        });
    }

    private IQueryable<Propuesta> AplicarBusqueda(
        IQueryable<Propuesta> pilotosQuery,
        PilotoQueryDto query)
    {
        if (query is null)
            throw new ArgumentNullException(nameof(query));

        if (string.IsNullOrWhiteSpace(query.Buscar))
            return pilotosQuery;

        var termino = query.Buscar.Trim();

        return pilotosQuery.Where(p =>
            p.Versiones.Any(v => v.EsActual && v.Titulo.Contains(termino)) ||
            p.CicloAcademico.Nombre.Contains(termino));
    }

    public async Task<PilotoDetailResponseDto?> GetDetailAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var propuestas = _context.Propuestas.AsNoTracking();
            var piloto = await ProyectarPropuestas(propuestas.Where(p => p.Id == id && p.EsPiloto))
                .FirstOrDefaultAsync();

            if (piloto is null)
                return null;

            var cicloVigenteId = await GetCicloVigenteIdAsync();
            var ciclosVigencia = await _context.CiclosAcademicos
                .AsNoTracking()
                .Where(c => _context.CiclosAcademicos.Any(inicio =>
                    inicio.Id == piloto.CicloAcademicoId && c.FechaInicio >= inicio.FechaInicio))
                .OrderBy(c => c.FechaInicio)
                .ThenBy(c => c.Id)
                .Take(3)
                .Select(c => new PilotoCicloVigenciaResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    EsCicloVigente = c.Id == cicloVigenteId
                })
                .ToListAsync();

            var derivadas = await ProyectarPropuestas(propuestas
                    .Where(p => p.PropuestaPilotoAntecedenteId == id)
                    .OrderBy(p => p.CicloAcademico.FechaInicio)
                    .ThenBy(p => p.Id))
                .ToListAsync();

            return new PilotoDetailResponseDto
            {
                Id = piloto.Id,
                CicloInicioId = piloto.CicloAcademicoId,
                CicloInicio = piloto.CicloAcademico,
                FechaCreacion = piloto.FechaRegistro,
                Activo = piloto.Activo,
                EstadoVigencia = CalcularEstadoVigencia(cicloVigenteId,
                    ciclosVigencia.Select(c => c.Id).ToList()),
                CiclosVigencia = ciclosVigencia,
                PropuestaOriginal = piloto,
                PropuestasDerivadas = derivadas
            };
        });
    }

    private static IQueryable<PilotoPropuestaResponseDto> ProyectarPropuestas(
        IQueryable<Propuesta> propuestas)
    {
        return propuestas.Select(p => new PilotoPropuestaResponseDto
        {
            Id = p.Id,
            CicloAcademicoId = p.CicloAcademicoId,
            CicloAcademico = p.CicloAcademico.Nombre,
            FechaRegistro = p.FechaRegistro,
            Activo = p.Activo,
            Versiones = p.Versiones
                .OrderBy(v => v.NumeroVersion)
                .Select(v => new PilotoVersionResponseDto
                {
                    Id = v.Id,
                    NumeroVersion = v.NumeroVersion,
                    VersionAnteriorId = v.VersionAnteriorId,
                    SublineaInvestigacionId =
                        v.SublineaInvestigacionId,
                    DocenteAuspicia = v.DocenteAuspicia,
                    TieneDocenteAuspiciante =
                        v.TieneDocenteAuspiciante,
                    EsProyectoFci = v.EsProyectoFci,
                    NombreFci = v.NombreFci,
                    Titulo = v.Titulo,
                    ObjetivoGeneral = v.ObjetivoGeneral,
                    ObjetivosEspecificos = v.ObjetivosEspecificos,
                    Alcance = v.Alcance,
                    Documento = v.Documento,
                    FechaCreacion = v.FechaCreacion,
                    EsActual = v.EsActual,

                    Revisiones = v.Revisiones
                        .OrderBy(r => r.FechaRevision)
                        .Select(r => new PilotoRevisionResponseDto
                        {
                            Id = r.Id,
                            AsignacionId = r.AsignacionId,
                            EstadoRevisionId = r.EstadoRevisionId,
                            EstadoRevision = r.EstadoRevision.Nombre,
                            EsFinal = r.EstadoRevision.EsFinal,
                            FechaRevision = r.FechaRevision,
                            Revisor = FormatearRevisor(
                                r.Asignacion.Usuario.Persona.Nombres,
                                r.Asignacion.Usuario.Persona.Apellidos),
                            Observaciones = r.Observaciones
                                .OrderBy(o => o.FechaObservacion)
                                .Select(o => new PilotoObservacionResponseDto
                                {
                                    Id = o.Id,
                                    Contenido = o.Contenido,
                                    FechaObservacion = o.FechaObservacion
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .ToList()
        });
    }

    private static string FormatearRevisor(string nombres, string apellidos) =>
        string.Join(" ", new[] { nombres, apellidos }
            .Where(nombre => !string.IsNullOrWhiteSpace(nombre)));

    private async Task<int?> GetCicloVigenteIdAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.EstadoCicloId == 1)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync();
    }

    private static string CalcularEstadoVigencia(
        int? cicloVigenteId,
        List<int> ciclosVigencia)
    {
        if (cicloVigenteId is null)
            return "Sin ciclo vigente";

        var posicion = ciclosVigencia.IndexOf(cicloVigenteId.Value);

        if (posicion == -1)
            return "Vencido";

        return posicion == 2
            ? "Por vencer"
            : "Vigente";
    }

    // =========================================================
    // VALIDACIONES DE EXISTENCIA
    // =========================================================

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AnyAsync(p => p.Id == id && p.EsPiloto);
        });
    }

    public async Task<bool> ExistsDisponibleAsync(int id, int cicloVigenteId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var cicloVigente = await _context.CiclosAcademicos
                .AsNoTracking()
                .Where(c => c.Id == cicloVigenteId)
                .Select(c => new { c.FechaInicio })
                .FirstOrDefaultAsync();

            if (cicloVigente is null)
                return false;

            return await _context.Propuestas
                .AsNoTracking()
                .AnyAsync(p => p.Id == id && p.EsPiloto && p.Activo &&
                    p.CicloAcademico.FechaInicio <= cicloVigente.FechaInicio &&
                    _context.CiclosAcademicos.Count(c =>
                        c.FechaInicio >= p.CicloAcademico.FechaInicio &&
                        c.FechaInicio <= cicloVigente.FechaInicio) <= 3);
        });
    }
}
