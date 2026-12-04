using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Academico;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.CiclosAcademicos.Request;
using AGPTUG.Models.CiclosAcademicos.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class CicloAcademicoRepository : ICicloAcademicoRepository
{
    private const int EstadoCicloVigenteId = 1;

    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public CicloAcademicoRepository(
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

            if (query.Orden.HasValue)
            {
                consulta = consulta.Where(c =>
                    c.Orden == query.Orden.Value);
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
                .OrderBy(c => c.Orden)
                .Select(c => new CicloAcademicoListResponseDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    Orden = c.Orden,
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
                    Orden = c.Orden,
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
                    Orden = c.Orden,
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
            Orden = request.Orden,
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
        ciclo.Orden = request.Orden;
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
}