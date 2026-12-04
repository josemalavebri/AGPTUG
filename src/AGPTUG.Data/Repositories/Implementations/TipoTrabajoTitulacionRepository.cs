using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.Usuarios;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class TipoTrabajoTitulacionRepository
    : ITipoTrabajoTitulacionRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public TipoTrabajoTitulacionRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<TipoTrabajoTitulacionListResponseDto>>
        GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.TiposTrabajosTitulacion
                .AsNoTracking()
                .OrderBy(t => t.Nombre)
                .Select(t => new TipoTrabajoTitulacionListResponseDto
                {
                    Id = t.Id,
                    Nombre = t.Nombre
                })
                .ToListAsync());
    }

    public async Task<TipoTrabajoTitulacionDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.TiposTrabajosTitulacion
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TipoTrabajoTitulacionDetailResponseDto
                {
                    Id = t.Id,
                    Nombre = t.Nombre,
                    TotalUsuarios = t.Personas.Count()
                })
                .FirstOrDefaultAsync());
    }

    public async Task CreateAsync(
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        var entity = new TipoTrabajoTitulacion
        {
            Nombre = request.Nombre
        };

        _context.TiposTrabajosTitulacion.Add(entity);

        await _persistenceService.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        var entity = await _context.TiposTrabajosTitulacion
            .FirstOrDefaultAsync(t => t.Id == id);

        if (entity is null)
            return false;

        entity.Nombre = request.Nombre;

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
