using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Propuestas;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Models.Propuestas.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class PropuestaRepository : IPropuestaRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PropuestaRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<PropuestaListResponseDto>> GetAllAsync(
        PropuestaQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var propuestas = _context.Propuestas
                .AsNoTracking()
                .AsQueryable();

            if (query.CicloAcademicoId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.CicloAcademicoId == query.CicloAcademicoId.Value);
            }

            if (query.EstudianteId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.Participaciones.Any(participacion =>
                        participacion.EstudianteId == query.EstudianteId.Value));
            }

            if (query.PilotoId.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.PilotoId == query.PilotoId.Value);
            }

            if (query.Activa.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.Activo == query.Activa.Value);
            }

            if (query.FechaDesde.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.FechaRegistro >= query.FechaDesde.Value);
            }

            if (query.FechaHasta.HasValue)
            {
                propuestas = propuestas.Where(p =>
                    p.FechaRegistro <= query.FechaHasta.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Buscar))
            {
                var termino = query.Buscar.Trim();

                propuestas = propuestas.Where(p =>
                    p.Versiones.Any(v =>
                        v.EsActual &&
                        v.Titulo.Contains(termino)) ||
                    p.Participaciones.Any(participacion =>
                        participacion.Estudiante.Cedula.Contains(termino) ||
                        participacion.Estudiante.Nombres.Contains(termino) ||
                        participacion.Estudiante.Apellidos.Contains(termino)));
            }

            return await propuestas
                .OrderByDescending(p => p.FechaRegistro)
                .Select(p => new PropuestaListResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,
                    PilotoId = p.PilotoId,

                    Titulo = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.Titulo)
                        .FirstOrDefault()!,

                    NumeroVersionActual = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.NumeroVersion)
                        .FirstOrDefault(),

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList()
                })
                .ToListAsync();
        });
    }

    public async Task<PropuestaDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PropuestaDetailResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    CicloAcademico = p.CicloAcademico.Nombre,
                    PilotoId = p.PilotoId,

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList(),

                    VersionActual = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => new VersionPropuestaResponseDto
                        {
                            Id = v.Id,
                            NumeroVersion = v.NumeroVersion,
                            VersionAnteriorId = v.VersionAnteriorId,
                            SublineaInvestigacionId = v.SublineaInvestigacionId,
                            SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                            Titulo = v.Titulo,
                            ObjetivoGeneral = v.ObjetivoGeneral,
                            ObjetivosEspecificos = v.ObjetivosEspecificos,
                            Alcance = v.Alcance,
                            Documento = v.Documento,
                            FechaCreacion = v.FechaCreacion,
                            EsActual = v.EsActual
                        })
                        .FirstOrDefault(),

                    Versiones = p.Versiones
                        .OrderByDescending(v => v.NumeroVersion)
                        .Select(v => new VersionPropuestaResponseDto
                        {
                            Id = v.Id,
                            NumeroVersion = v.NumeroVersion,
                            VersionAnteriorId = v.VersionAnteriorId,
                            SublineaInvestigacionId = v.SublineaInvestigacionId,
                            SublineaInvestigacion = v.SublineaInvestigacion.Nombre,
                            Titulo = v.Titulo,
                            ObjetivoGeneral = v.ObjetivoGeneral,
                            ObjetivosEspecificos = v.ObjetivosEspecificos,
                            Alcance = v.Alcance,
                            Documento = v.Documento,
                            FechaCreacion = v.FechaCreacion,
                            EsActual = v.EsActual
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<PropuestaResponseDto?> CreateAsync(
        int cicloAcademicoId,
        PropuestaCreateRequestDto request)
    {
        var propuesta = new Propuesta
        {
            CicloAcademicoId = cicloAcademicoId,
            PilotoId = request.PilotoId,
            Activo = true,

            Participaciones = request.EstudiantesIds
                .Distinct()
                .Select(estudianteId => new ParticipacionPropuesta
                {
                    EstudianteId = estudianteId,
                    CicloAcademicoId = cicloAcademicoId
                })
                .ToList(),

            Versiones =
            [
                new VersionPropuesta
                {
                    NumeroVersion = 1,
                    VersionAnteriorId = null,
                    SublineaInvestigacionId = request.SublineaInvestigacionId,
                    Titulo = request.Titulo,
                    ObjetivoGeneral = request.ObjetivoGeneral,
                    ObjetivosEspecificos = request.ObjetivosEspecificos,
                    Alcance = request.Alcance,
                    Documento = request.Documento,
                    EsActual = true
                }
            ]
        };

        _context.Propuestas.Add(propuesta);

        await _persistenceService.SaveChangesAsync();

        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AsNoTracking()
                .Where(p => p.Id == propuesta.Id)
                .Select(p => new PropuestaResponseDto
                {
                    Id = p.Id,
                    FechaRegistro = p.FechaRegistro,
                    Activa = p.Activo,
                    CicloAcademicoId = p.CicloAcademicoId,
                    PilotoId = p.PilotoId,

                    NumeroVersionActual = p.Versiones
                        .Where(v => v.EsActual)
                        .Select(v => v.NumeroVersion)
                        .FirstOrDefault(),

                    Participantes = p.Participaciones
                        .Where(participacion =>
                            participacion.CicloAcademicoId == p.CicloAcademicoId)
                        .Select(participacion =>
                            new PropuestaParticipanteResponseDto
                            {
                                EstudianteId = participacion.EstudianteId,
                                Cedula = participacion.Estudiante.Cedula,
                                Nombres = participacion.Estudiante.Nombres,
                                Apellidos = participacion.Estudiante.Apellidos,
                                Correo = participacion.Estudiante.Correo
                            })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<bool> UpdateAsync(
        int id,
        PropuestaUpdateRequestDto request)
    {
        var propuesta = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .FirstOrDefaultAsync(p => p.Id == id);
        });

        if (propuesta is null)
            return false;

        propuesta.Activo = request.Activa;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Propuestas
                .AnyAsync(p => p.Id == id);
        });
    }
}