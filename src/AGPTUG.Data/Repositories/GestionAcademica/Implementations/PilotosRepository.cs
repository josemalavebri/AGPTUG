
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
            var cicloVigente = await GetCicloVigenteAsync();

            var ciclos = await _context.CiclosAcademicos
                .AsNoTracking()
                .OrderBy(c => c.FechaInicio)
                .ThenBy(c => c.Id)
                .ToListAsync();

            var pilotosQuery = _context.Propuestas
                .AsNoTracking()
                .Where(p => p.EsPiloto);

            // Búsqueda opcional
            pilotosQuery = AplicarBusqueda(pilotosQuery, query);
            var pilotos = await pilotosQuery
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
                            cicloVigente?.Id,
                            ciclosVigencia),

                        TotalPropuestasRelacionadas =
                            p.TotalPropuestasRelacionadas
                    };
                })
                .OrderBy(p => p.EstadoVigencia == "Vencido")
                .ThenBy(p => p.Titulo)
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
            // Datos principales del piloto
            var piloto = await GetPilotoAsync(id);

            if (piloto is null)
                return null;

            // Ciclos de vigencia
            var cicloVigente = await GetCicloVigenteAsync();

            var ciclosVigencia = await GetCiclosVigenciaAsync(
                piloto.CicloAcademicoId);

            // Recuperar propuestas derivadas
            var propuestasDerivadas = await GetPropuestasDerivadasAsync(
                piloto.Id);

            // Recuperar propuesta original y derivadas
            var propuestas = await GetPropuestasAsync(
                piloto.Id,
                propuestasDerivadas);

            // Recuperar versiones, revisiones y observaciones
            var propuestasIds = propuestas
                .Select(p => p.Id)
                .ToList();

            var versiones = await GetVersionesAsync(propuestasIds);

            // Asociar versiones con sus respectivas propuestas
            AsociarVersiones(propuestas, versiones);

            // Identificar propuesta original
            var propuestaOrigen = propuestas.First(
                p => p.Id == piloto.Id);

            // Construir respuesta
            return BuildDetailResponse(
                piloto,
                cicloVigente,
                ciclosVigencia,
                propuestaOrigen,
                propuestasDerivadas,
                propuestas);
        });
    }

    // =========================================================
    // CONSULTAS DE PILOTO Y PROPUESTAS
    // =========================================================

    private async Task<Propuesta?> GetPilotoAsync(int id)
    {
        return await _context.Propuestas
            .AsNoTracking()
            .Include(p => p.CicloAcademico)
            .FirstOrDefaultAsync(p => p.Id == id && p.EsPiloto);
    }

    private async Task<List<Propuesta>> GetPropuestasDerivadasAsync(
        int pilotoId)
    {
        return await _context.Set<Propuesta>()
            .AsNoTracking()
            .Include(p => p.CicloAcademico)
            .Where(p => p.PropuestaPilotoAntecedenteId == pilotoId)
            .OrderBy(p => p.CicloAcademico.FechaInicio)
            .ThenBy(p => p.Id)
            .ToListAsync();
    }

    private async Task<List<Propuesta>> GetPropuestasAsync(
        int propuestaOrigenId,
        List<Propuesta> propuestasDerivadas)
    {
        var propuestasIds = propuestasDerivadas
            .Select(p => p.Id)
            .Append(propuestaOrigenId)
            .Distinct()
            .ToList();

        return await _context.Set<Propuesta>()
            .AsNoTracking()
            .Include(p => p.CicloAcademico)
            .Where(p => propuestasIds.Contains(p.Id))
            .ToListAsync();
    }

    // =========================================================
    // CONSULTA DE VERSIONES, REVISIONES Y OBSERVACIONES
    // =========================================================

    private async Task<List<VersionPropuesta>> GetVersionesAsync(
        List<int> propuestasIds)
    {
        if (propuestasIds.Count == 0)
            return [];

        return await _context.Set<VersionPropuesta>()
            .AsNoTracking()

            .Where(v => propuestasIds.Contains(v.PropuestaId))

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.EstadoRevision)

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.Asignacion)
                    .ThenInclude(a => a.Usuario)
                        .ThenInclude(u => u.Persona)

            .Include(v => v.Revisiones)
                .ThenInclude(r => r.Observaciones)

            .OrderBy(v => v.NumeroVersion)
            .ToListAsync();
    }

    private static void AsociarVersiones(
        List<Propuesta> propuestas,
        List<VersionPropuesta> versiones)
    {
        foreach (var propuesta in propuestas)
        {
            propuesta.Versiones = versiones
                .Where(v => v.PropuestaId == propuesta.Id)
                .OrderBy(v => v.NumeroVersion)
                .ToList();
        }
    }

    // =========================================================
    // CONSTRUCCION DEL DTO PRINCIPAL
    // =========================================================

    private static PilotoDetailResponseDto BuildDetailResponse(
        Propuesta piloto,
        CicloAcademico? cicloVigente,
        List<CicloAcademico> ciclosVigencia,
        Propuesta propuestaOrigen,
        List<Propuesta> propuestasDerivadas,
        List<Propuesta> propuestas)
    {
        var propuestasPorId = propuestas.ToDictionary(p => p.Id);

        return new PilotoDetailResponseDto
        {
            Id = piloto.Id,
            CicloInicioId = piloto.CicloAcademicoId,
            CicloInicio = piloto.CicloAcademico.Nombre,
            FechaCreacion = piloto.FechaRegistro,
            Activo = piloto.Activo,

            EstadoVigencia = CalcularEstadoVigencia(
                cicloVigente?.Id,
                ciclosVigencia),

            CiclosVigencia = ciclosVigencia
                .Select(c => new PilotoCicloVigenciaResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    EsCicloVigente = cicloVigente is not null &&
                                     c.Id == cicloVigente.Id
                })
                .ToList(),

            PropuestaOriginal = MapPropuesta(propuestaOrigen),

            PropuestasDerivadas = propuestasDerivadas
                .Select(p => MapPropuesta(propuestasPorId[p.Id]))
                .ToList()
        };
    }

    // =========================================================
    // MAPEO DE PROPUESTAS Y VERSIONES
    // =========================================================

    private static PilotoPropuestaResponseDto MapPropuesta(
        Propuesta propuesta)
    {
        return new PilotoPropuestaResponseDto
        {
            Id = propuesta.Id,
            CicloAcademicoId = propuesta.CicloAcademicoId,
            CicloAcademico = propuesta.CicloAcademico.Nombre,
            FechaRegistro = propuesta.FechaRegistro,
            Activo = propuesta.Activo,

            Versiones = propuesta.Versiones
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
                        .Select(MapRevision)
                        .ToList()
                })
                .ToList()
        };
    }

    // =========================================================
    // MAPEO DE REVISIONES Y OBSERVACIONES
    // =========================================================

    private static PilotoRevisionResponseDto MapRevision(
        Revision revision)
    {
        return new PilotoRevisionResponseDto
        {
            Id = revision.Id,
            AsignacionId = revision.AsignacionId,
            EstadoRevisionId = revision.EstadoRevisionId,
            EstadoRevision = revision.EstadoRevision.Nombre,
            EsFinal = revision.EstadoRevision.EsFinal,
            FechaRevision = revision.FechaRevision,

            Revisor = string.Join(
                " ",
                new[]
                {
                    revision.Asignacion.Usuario.Persona.Nombres,
                    revision.Asignacion.Usuario.Persona.Apellidos
                }.Where(nombre => !string.IsNullOrWhiteSpace(nombre))),

            Observaciones = revision.Observaciones
                .OrderBy(o => o.FechaObservacion)
                .Select(o => new PilotoObservacionResponseDto
                {
                    Id = o.Id,
                    Contenido = o.Contenido,
                    FechaObservacion = o.FechaObservacion
                })
                .ToList()
        };
    }

    // =========================================================
    // CICLOS ACADEMICOS
    // =========================================================

    private async Task<CicloAcademico?> GetCicloVigenteAsync()
    {
        return await _context.CiclosAcademicos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.EstadoCicloId == 1);
    }

    private async Task<List<CicloAcademico>> GetCiclosVigenciaAsync(
        int cicloInicioId)
    {
        var cicloInicio = await _context.CiclosAcademicos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == cicloInicioId);

        if (cicloInicio is null)
            return [];

        return await _context.CiclosAcademicos
            .AsNoTracking()
            .Where(c => c.FechaInicio >= cicloInicio.FechaInicio)
            .OrderBy(c => c.FechaInicio)
            .ThenBy(c => c.Id)
            .Take(3)
            .ToListAsync();
    }

    private static string CalcularEstadoVigencia(
        int? cicloVigenteId,
        List<CicloAcademico> ciclosVigencia)
    {
        if (cicloVigenteId is null)
            return "Sin ciclo vigente";

        var posicion = ciclosVigencia.FindIndex(
            c => c.Id == cicloVigenteId.Value);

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
