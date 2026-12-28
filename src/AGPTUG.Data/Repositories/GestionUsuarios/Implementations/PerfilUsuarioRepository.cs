using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response.Options;

namespace AGPTUG.Data.Repositories.GestionUsuarios.Implementations;

public class PerfilUsuarioRepository : IPerfilUsuarioRepository
{
    private readonly AGPTUGDbContext _context;
    private readonly IPersistenceService _persistenceService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public PerfilUsuarioRepository(
        AGPTUGDbContext context,
        IPersistenceService persistenceService,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _persistenceService = persistenceService;
        _passwordHasher = passwordHasher;
    }

    // ==========================================
    // CONSULTAR PERFIL
    // ==========================================

    public async Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(
        int usuarioId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            var perfil = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == usuarioId)
                .Select(u => new PerfilUsuarioEditResponseDto
                {
                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,
                    Correo = u.Persona.CorreoPersonal,
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoInstitucional = u.Persona.CorreoInstitucional,
                    Telefono = u.Persona.Telefono,
                    TienePerfilDocente = u.Persona.PerfilDocente != null,
                    TituloTercerNivel = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.TituloTercerNivel : string.Empty,
                    TituloCuartoNivel = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.TituloCuartoNivel : null,
                    TipoTrabajoTitulacionId = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.TipoTrabajoTitulacionId : 0,
                    TipoTrabajoTitulacion = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.TipoTrabajoTitulacion.Nombre : string.Empty,
                    AreasConocimientoIds = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.AreasConocimiento
                            .Select(a => a.AreaConocimientoId).ToList() : new List<int>(),
                    AreasConocimiento = u.Persona.PerfilDocente != null
                        ? u.Persona.PerfilDocente.AreasConocimiento
                            .Select(a => a.AreaConocimiento.Nombre).ToList() : new List<string>()
                })
                .FirstOrDefaultAsync();

            if (perfil is null)
                return null;

            perfil.TiposTrabajosTitulacion =
                await _context.TiposTrabajosTitulacion
                    .AsNoTracking()
                    .Select(t => new TipoTrabajoTitulacionOptionDto
                    {
                        Id = t.Id,
                        Nombre = t.Nombre
                    })
                    .ToListAsync();

            perfil.AreasConocimientoDisponibles =
                await _context.AreasConocimiento
                    .AsNoTracking()
                    .Select(a => new AreaConocimientoOptionDto
                    {
                        Id = a.Id,
                        Nombre = a.Nombre
                    })
                    .ToListAsync();

            return perfil;
        });
    }


    // ==========================================
    // CONSULTAR INFORMACIÓN DEL REVISOR
    // ==========================================

    // ==========================================
    // CONSULTAR INFORMACIÓN DEL REVISOR
    // ==========================================

    public async Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        int usuarioId)
    {
        return await _persistenceService.ExecuteAsync(async () =>
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == usuarioId)
                .Select(u => new PerfilUsuarioDetailResponseDto
                {
                    Id = u.Id,

                    Cedula = u.Persona.Cedula,
                    Nombres = u.Persona.Nombres,
                    Apellidos = u.Persona.Apellidos,

                    Correo = u.Persona.CorreoPersonal,
                    CorreoPersonal = u.Persona.CorreoPersonal,
                    CorreoInstitucional = u.Persona.CorreoInstitucional,
                    Telefono = u.Persona.Telefono,

                    TituloTercerNivel =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.TituloTercerNivel
                            : null,

                    TituloCuartoNivel =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.TituloCuartoNivel
                            : null,

                    TipoTrabajoTitulacion =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.TipoTrabajoTitulacion.Nombre
                            : null,

                    Carrera = u.Persona.Carrera != null
                        ? u.Persona.Carrera.Nombre
                        : null,

                    AreasConocimiento =
                        u.Persona.PerfilDocente != null
                            ? u.Persona.PerfilDocente.AreasConocimiento
                                .Select(a => a.AreaConocimiento.Nombre)
                                .ToList()
                            : new List<string>()
                })
                .FirstOrDefaultAsync();
        });
    }
    // ==========================================
    // ACTUALIZAR PERFIL
    // ==========================================

    public async Task<bool> UpdateAsync(
        int usuarioId,
        PerfilUsuarioUpdateRequestDto request)
    {
        return await _persistenceService.ExecuteInTransactionAsync(
            async () =>
            {
                var usuario = await _context.Usuarios
                    .Include(u => u.Persona)
                    .ThenInclude(p => p.Estudiante)
                    .Include(u => u.Persona)
                    .ThenInclude(p => p.PerfilDocente)
                    .ThenInclude(p => p!.AreasConocimiento)
                    .FirstOrDefaultAsync(u => u.Id == usuarioId);

                if (usuario is null)
                    return false;

                var persona = usuario.Persona;
                var perfilDocente = persona.PerfilDocente;

                // Validar datos personales.
                if (string.IsNullOrWhiteSpace(request.Cedula) ||
                    string.IsNullOrWhiteSpace(request.Nombres) ||
                    string.IsNullOrWhiteSpace(request.Apellidos) ||
                    string.IsNullOrWhiteSpace(request.CorreoPersonal) ||
                    string.IsNullOrWhiteSpace(request.Telefono))
                {
                    return false;
                }

                // Validar que la cédula no esté registrada
                // en otra persona.
                var cedulaExiste = await _context.Personas
                    .AnyAsync(p =>
                        p.Id != persona.Id &&
                        p.Cedula == request.Cedula);

                if (cedulaExiste)
                    return false;

                var areasIds = request.AreasConocimientoIds?.Distinct().ToList() ?? [];
                if (perfilDocente is not null)
                {
                    if (string.IsNullOrWhiteSpace(request.TituloTercerNivel) ||
                        areasIds.Count == 0 ||
                        !await _context.TiposTrabajosTitulacion.AnyAsync(t =>
                            t.Id == request.TipoTrabajoTitulacionId) ||
                        await _context.AreasConocimiento.CountAsync(a => areasIds.Contains(a.Id)) != areasIds.Count)
                        return false;
                }

                // Actualizar Persona.
                persona.Cedula = request.Cedula.Trim();
                persona.Nombres = request.Nombres.Trim();
                persona.Apellidos = request.Apellidos.Trim();
                persona.CorreoPersonal = request.CorreoPersonal.Trim();
                if (persona.Estudiante is null || !string.IsNullOrWhiteSpace(request.CorreoInstitucional))
                    persona.CorreoInstitucional = string.IsNullOrWhiteSpace(request.CorreoInstitucional)
                        ? null : request.CorreoInstitucional.Trim();
                persona.Telefono = request.Telefono.Trim();

                if (perfilDocente is not null)
                {
                    perfilDocente.TituloTercerNivel = request.TituloTercerNivel.Trim();
                    perfilDocente.TituloCuartoNivel = request.TituloCuartoNivel?.Trim();
                    perfilDocente.TipoTrabajoTitulacionId = request.TipoTrabajoTitulacionId;
                    perfilDocente.AreasConocimiento.Clear();
                    foreach (var areaId in areasIds)
                        perfilDocente.AreasConocimiento.Add(new PerfilDocenteAreaConocimiento
                        {
                            PerfilDocenteId = perfilDocente.Id,
                            AreaConocimientoId = areaId
                        });
                }

                await _persistenceService.SaveChangesAsync();

                return true;
            });
    }

    // ==========================================
    // ACTUALIZAR CONTRASEÑA
    // ==========================================

    public async Task<bool> UpdatePasswordAsync(
        int usuarioId,
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        return await _persistenceService.ExecuteInTransactionAsync(
            async () =>
            {
                if (string.IsNullOrWhiteSpace(request.ContrasenaActual) ||
                    string.IsNullOrWhiteSpace(request.NuevaContrasena) ||
                    string.IsNullOrWhiteSpace(request.ConfirmarContrasena))
                {
                    return false;
                }

                // Verificar confirmación.
                if (request.NuevaContrasena !=
                    request.ConfirmarContrasena)
                {
                    return false;
                }

                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Id == usuarioId);

                if (usuario is null)
                    return false;

                // Verificar contraseña actual.
                var resultado = _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.ContrasenaHash,
                    request.ContrasenaActual);

                if (resultado == PasswordVerificationResult.Failed)
                    return false;

                // Generar nuevo hash.
                usuario.ContrasenaHash = _passwordHasher.HashPassword(
                    usuario,
                    request.NuevaContrasena);

                await _persistenceService.SaveChangesAsync();

                return true;
            });
    }
}
