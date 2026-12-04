using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Repositories.Interfaces;
using AGPTUG.Data.Services.Interfaces;
using AGPTUG.Models.Usuarios.Response;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Data.Repositories.Implementations;

public class RolRepository : IRolRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;

    public RolRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService)
    {
        _context = context;
        _persistenceService = persistenceService;
    }

    public async Task<List<UsuarioRolResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Nombre)
                .Select(r => new UsuarioRolResponseDto
                {
                    Id = r.Id,
                    Nombre = r.Nombre
                })
                .ToListAsync());
    }

    public async Task<UsuarioRolResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
            await _context.Roles
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new UsuarioRolResponseDto
                {
                    Id = r.Id,
                    Nombre = r.Nombre
                })
                .FirstOrDefaultAsync());
    }
}