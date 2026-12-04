using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Pilotos;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Pilotos.Request;
using AGPTUG.Models.Pilotos.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class PilotoRepository : IPilotoRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public PilotoRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<PilotoListResponseDto>> GetAllAsync(
        PilotoQueryDto query)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var pilotos = _context.Pilotos
                .AsNoTracking()
                .AsQueryable();

            if (query.CicloInicioId.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.CicloInicioId == query.CicloInicioId.Value);
            }

            if (query.Activo.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.Activo == query.Activo.Value);
            }

            if (query.CicloAcademicoId.HasValue)
            {
                pilotos = pilotos.Where(p =>
                    p.PropuestasDerivadas.Any(propuesta =>
                        propuesta.CicloAcademicoId ==
                        query.CicloAcademicoId.Value));
            }

            return await pilotos
                .OrderByDescending(p => p.CicloInicio.Orden)
                .Select(p => new PilotoListResponseDto
                {
                    Id = p.Id,
                    VersionAprobadaId = p.VersionAprobadaId,
                    Titulo = p.VersionAprobada.Titulo,
                    CicloInicioId = p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    Activo = p.Activo
                })
                .ToListAsync();
        });
    }

    public async Task<PilotoDetailResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PilotoDetailResponseDto
                {
                    Id = p.Id,
                    VersionAprobadaId = p.VersionAprobadaId,
                    Titulo = p.VersionAprobada.Titulo,
                    CicloInicioId = p.CicloInicioId,
                    CicloInicio = p.CicloInicio.Nombre,
                    Activo = p.Activo,
                    NumeroVersion = p.VersionAprobada.NumeroVersion,
                   // PropuestasDerivadas = p.PropuestasDerivadas.Count()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<PilotoDetailResponseDto?> CreateAsync(
        int cicloInicioId,
        PilotoCreateRequestDto request)
    {
        var piloto = new Piloto
        {
            VersionAprobadaId = request.VersionAprobadaId,
            CicloInicioId = cicloInicioId,
            Activo = true
        };

        _context.Pilotos.Add(piloto);

        await _persistenceService.SaveChangesAsync();

        return await GetByIdAsync(piloto.Id);
    }

    public async Task<bool> UpdateAsync(
        int id,
        PilotoUpdateRequestDto request)
    {
        var piloto = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .FirstOrDefaultAsync(p => p.Id == id);
        });

        if (piloto is null)
            return false;

        piloto.Activo = request.Activo;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AnyAsync(p => p.Id == id);
        });
    }

    public async Task<bool> ExistsByVersionAprobadaAsync(
        int versionPropuestaId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Pilotos
                .AnyAsync(p =>
                    p.VersionAprobadaId == versionPropuestaId);
        });
    }
}