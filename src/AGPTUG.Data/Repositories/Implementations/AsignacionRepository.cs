using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Revisiones;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Asignaciones.Request;
using AGPTUG.Models.Asignaciones.Response;
using AGPTUG.Models.Revisiones.Response;
using Microsoft.EntityFrameworkCore;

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

    public async Task<List<AsignacionListResponseDto>> GetAllAsync(
        AsignacionQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var asignaciones = _context.Asignaciones
                .AsNoTracking()
                .AsQueryable();

            if (query.UsuarioId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.UsuarioId == query.UsuarioId.Value);
            }

            if (query.EstadoAsignacionId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.EstadoAsignacionId == query.EstadoAsignacionId.Value);
            }

            if (query.CicloAcademicoId.HasValue)
            {
                asignaciones = asignaciones.Where(a =>
                    a.Propuesta.CicloAcademicoId ==
                    query.CicloAcademicoId.Value);
            }

            return await asignaciones
                .OrderByDescending(a => a.FechaAsignacion)
                .Select(a => new AsignacionListResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion
                })
                .ToListAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new AsignacionDetailResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion,

                    Revisiones = a.Revisiones
                        .OrderByDescending(r => r.FechaRevision)
                        .Select(r => new RevisionResponseDto
                        {
                            Id = r.Id,
                            VersionPropuestaId = r.VersionPropuestaId,
                            NumeroVersion = r.VersionPropuesta.NumeroVersion,
                            AsignacionId = r.AsignacionId,
                            EstadoRevisionId = r.EstadoRevisionId,
                            EstadoRevision = r.EstadoRevision.Nombre,
                            Fecha = r.FechaRevision,

                            Observaciones = r.Observaciones
                                .OrderBy(o => o.FechaObservacion)
                                .Select(o => new ObservacionResponseDto
                                {
                                    Id = o.Id,
                                    RevisionId = o.RevisionId,
                                    Contenido = o.Contenido,
                                    Fecha = o.FechaObservacion
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(
        int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var asignacionVigenteId = await _context.Asignaciones
                .AsNoTracking()
                .Where(a =>
                    a.PropuestaId == propuestaId &&
                    a.FechaFinalizacion == null)
                .OrderByDescending(a => a.FechaAsignacion)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync();

            if (!asignacionVigenteId.HasValue)
                return null;

            return await _context.Asignaciones
                .AsNoTracking()
                .Where(a => a.Id == asignacionVigenteId.Value)
                .Select(a => new AsignacionDetailResponseDto
                {
                    Id = a.Id,
                    PropuestaId = a.PropuestaId,

                    TituloPropuesta = a.Propuesta.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    UsuarioId = a.UsuarioId,

                    Revisor = a.Usuario.Persona.Nombres + " " +
                              a.Usuario.Persona.Apellidos,

                    EstadoAsignacionId = a.EstadoAsignacionId,
                    EstadoAsignacion = a.EstadoAsignacion.Nombre,
                    FechaAsignacion = a.FechaAsignacion,

                    Revisiones = a.Revisiones
                        .OrderByDescending(r => r.FechaRevision)
                        .Select(r => new RevisionResponseDto
                        {
                            Id = r.Id,
                            VersionPropuestaId = r.VersionPropuestaId,
                            NumeroVersion = r.VersionPropuesta.NumeroVersion,
                            AsignacionId = r.AsignacionId,
                            EstadoRevisionId = r.EstadoRevisionId,
                            EstadoRevision = r.EstadoRevision.Nombre,
                            Fecha = r.FechaRevision,

                            Observaciones = r.Observaciones
                                .OrderBy(o => o.FechaObservacion)
                                .Select(o => new ObservacionResponseDto
                                {
                                    Id = o.Id,
                                    RevisionId = o.RevisionId,
                                    Contenido = o.Contenido,
                                    Fecha = o.FechaObservacion
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<AsignacionDetailResponseDto?> CreateAsync(
        AsignacionCreateRequestDto request)
    {
        var asignacion = new Asignacion
        {
            PropuestaId = request.PropuestaId,
            UsuarioId = request.UsuarioId,
            EstadoAsignacionId = 2
        };

        _context.Asignaciones.Add(asignacion);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(asignacion.Id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AnyAsync(a => a.Id == id);
        });
    }

    public async Task<bool> ExistsByPropuestaAsync(int propuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Asignaciones
                .AnyAsync(a => a.PropuestaId == propuestaId);
        });
    }
}