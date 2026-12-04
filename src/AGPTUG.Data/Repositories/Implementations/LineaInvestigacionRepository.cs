using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Investigacion;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Investigacion.Request;
using AGPTUG.Models.Investigacion.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class LineaInvestigacionRepository
    : ILineaInvestigacionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public LineaInvestigacionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<LineaInvestigacionListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.LineasInvestigacion
                .AsNoTracking()
                .OrderBy(l => l.Nombre)
                .Select(l => new LineaInvestigacionListResponseDto
                {
                    Id = l.Id,
                    Nombre = l.Nombre,
                    TotalSublineas = l.Sublineas.Count()
                })
                .ToListAsync());
    }

    public async Task<LineaInvestigacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.LineasInvestigacion
                .AsNoTracking()
                .Where(l => l.Id == id)
                .Select(l => new LineaInvestigacionDetailResponseDto
                {
                    Id = l.Id,
                    Nombre = l.Nombre,
                    Descripcion = l.Descripcion,
                    Sublineas = l.Sublineas
                        .OrderBy(s => s.Nombre)
                        .Select(s => new SublineaInvestigacionResponseDto
                        {
                            Id = s.Id,
                            Nombre = s.Nombre,
                            Descripcion = s.Descripcion,
                            LineaInvestigacionId =
                                s.LineaInvestigacionId
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync());
    }

    public async Task<SublineaInvestigacionResponseDto?>
        GetSublineaByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.SublineasInvestigacion
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new SublineaInvestigacionResponseDto
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    LineaInvestigacionId = s.LineaInvestigacionId
                })
                .FirstOrDefaultAsync());
    }

    public async Task<LineaInvestigacionDetailResponseDto?> CreateAsync(
        LineaInvestigacionCreateRequestDto request)
    {
        var linea = new LineaInvestigacion
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion
        };

        _context.LineasInvestigacion.Add(linea);

        await _persistenceService.SaveChangesAsync();

        return new LineaInvestigacionDetailResponseDto
        {
            Id = linea.Id,
            Nombre = linea.Nombre,
            Descripcion = linea.Descripcion
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        var linea = await _context.LineasInvestigacion
            .FirstOrDefaultAsync(l => l.Id == id);

        if (linea is null)
            return false;

        linea.Nombre = request.Nombre;
        linea.Descripcion = request.Descripcion;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<SublineaInvestigacionResponseDto?>
        CreateSublineaAsync(SublineaInvestigacionCreateRequestDto request)
    {
        var sublinea = new SublineaInvestigacion
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            LineaInvestigacionId = request.LineaInvestigacionId
        };

        _context.SublineasInvestigacion.Add(sublinea);

        await _persistenceService.SaveChangesAsync();

        return new SublineaInvestigacionResponseDto
        {
            Id = sublinea.Id,
            Nombre = sublinea.Nombre,
            Descripcion = sublinea.Descripcion,
            LineaInvestigacionId = sublinea.LineaInvestigacionId
        };
    }

    public async Task<bool> UpdateSublineaAsync(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        var sublinea = await _context.SublineasInvestigacion
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sublinea is null)
            return false;

        sublinea.Nombre = request.Nombre;
        sublinea.Descripcion = request.Descripcion;
        sublinea.LineaInvestigacionId = request.LineaInvestigacionId;

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.LineasInvestigacion
                .AnyAsync(l => l.Id == id));
    }

    public async Task<bool> ExistsSublineaAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(
            () => _context.SublineasInvestigacion
                .AnyAsync(s => s.Id == id));
    }
}