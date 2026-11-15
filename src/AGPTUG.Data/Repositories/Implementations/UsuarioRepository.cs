
using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities;
using AGPTUG.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;
using AGPTUG.Models.Usuario.Request;
using AGPTUG.Models.Usuario.Response;
using AGPTUG.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AGPTUG.Data.Repositories.Implementations;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _persistenceService = persistenceService;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UsuarioListResponseDto>> GetAllAsync()
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Select(usuario => new UsuarioListResponseDto
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Correo = usuario.Correo,

                    Roles = _context.UsuariosRoles
                        .Where(ur => ur.UsuarioId == usuario.Id)
                        .Select(ur => new UsuarioRolResponseDto
                        {
                            Id = ur.Rol.Id,
                            Nombre = ur.Rol.Nombre
                        })
                        .ToList()
                })
                .ToListAsync();
        });
    }

    public async Task<UsuarioByIdResponseDto?> GetByIdAsync(int id)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Where(usuario => usuario.Id == id)
                .Select(usuario => new UsuarioByIdResponseDto
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Correo = usuario.Correo,

                    Roles = _context.UsuariosRoles
                        .Where(ur => ur.UsuarioId == usuario.Id)
                        .Select(ur => new UsuarioRolResponseDto
                        {
                            Id = ur.Rol.Id,
                            Nombre = ur.Rol.Nombre
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        });
    }

    public async Task<UsuarioResponseDto> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        var usuario = new Usuario
        {
            Nombre = request.Nombre,
            Correo = request.Correo
        };

        usuario.Contrasena = _passwordHasher.HashPassword(
            usuario,
            request.Contrasena
        );

        _context.Usuarios.Add(usuario);

        await _persistenceService.SaveChangesAsync();

        var idsRoles = request.IdsRoles.Distinct().ToList();

        var roles = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .Where(rol => idsRoles.Contains(rol.Id))
                .ToListAsync();
        });

        if (roles.Count != idsRoles.Count)
        {
            throw new PersistenceException(
                ErrorCode.PersistenceWrite,
                PersistenceMessages.ERROR_GUARDAR
            );
        }

        var asignaciones = roles.Select(rol => new UsuarioRrol
        {
            UsuarioId = usuario.Id,
            RolId = rol.Id
        });

        _context.UsuariosRoles.AddRange(asignaciones);

        await _persistenceService.SaveChangesAsync();

        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo
        };
    }

    public async Task<bool> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(usuario => usuario.Id == id);
        });

        if (usuario is null)
            return false;

        var idsRoles = request.IdsRoles.Distinct().ToList();

        var roles = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Roles
                .Where(rol => idsRoles.Contains(rol.Id))
                .ToListAsync();
        });

        if (roles.Count != idsRoles.Count)
        {
            throw new PersistenceException(
                ErrorCode.PersistenceWrite,
                PersistenceMessages.ERROR_GUARDAR
            );
        }
        usuario.Nombre = request.Nombre;
        usuario.Correo = request.Correo;

        var asignacionesActuales = await _persistenceService.ExecuteAsync(
            async () =>
            {
                return await _context.UsuariosRoles
                    .Where(ur => ur.UsuarioId == id)
                    .ToListAsync();
            });

        _context.UsuariosRoles.RemoveRange(asignacionesActuales);

        var nuevasAsignaciones = roles.Select(rol => new UsuarioRrol
        {
            UsuarioId = id,
            RolId = rol.Id
        });

        _context.UsuariosRoles.AddRange(nuevasAsignaciones);

        await _persistenceService.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var usuario = await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(usuario => usuario.Id == id);
        });

        if (usuario is null)
            return false;

        _context.Usuarios.Remove(usuario);

        await _persistenceService.SaveChangesAsync();

        return true;
    }
}
