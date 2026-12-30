namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class UsuariosService : IUsuariosService, IUsuarioCreateValidationService
{
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IUsuariosBusinessValidator _validator;
    private readonly IEstudiantesRepository _estudianteRepository;

    public UsuariosService(
        IUsuariosRepository usuarioRepository,
        IUsuariosBusinessValidator validator,
        IEstudiantesRepository estudianteRepository)
    {
        _usuarioRepository = usuarioRepository;
        _validator = validator;
        _estudianteRepository = estudianteRepository;
    }

    public async Task<PagedResult<UsuarioListResponseDto>> GetAllAsync(UsuarioQueryDto query)
    {
        return await _usuarioRepository.GetAllAsync(query);
    }

    public async Task<UsuarioDetailResponseDto?> GetByIdAsync(
        int id)
    {
        return (await _usuarioRepository.GetByIdAsync(id))
            .RequireFound("El usuario no existe.");
    }

    public async Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request)
    {
        _validator.ValidateCreate(request);
        var errors = await GetCreateErrorsAsync(request);
        if (errors.Count > 0)
            throw new BusinessException(ErrorCode.Validation,
                "La solicitud contiene datos inválidos o ya registrados.", errors);

        var usuario = await _usuarioRepository.CreateAsync(request);

        return usuario.RequireFound("No se pudo crear el usuario.");
    }

    public async Task<IReadOnlyDictionary<string, string[]>> GetCreateErrorsAsync(
        UsuarioCreateRequestDto request)
    {
        var cedula = request.Cedula?.Trim() ?? string.Empty;
        var correoPersonal = request.CorreoPersonal?.Trim() ?? string.Empty;
        var correoInstitucional = request.CorreoInstitucional?.Trim() ?? string.Empty;
        var cedulaUsuario = cedula.Length > 0 &&
            await _usuarioRepository.ExistsByCedulaAsync(cedula);
        var cedulaEstudiante = cedula.Length > 0 &&
            await _estudianteRepository.ExistsByCedulaAsync(cedula);
        var correoPersonalDuplicado = correoPersonal.Length > 0 &&
            await _usuarioRepository.ExistsByCorreoPersonalEnOtraPersonaAsync(correoPersonal, cedula);
        var correoInstitucionalDuplicado = correoInstitucional.Length > 0 &&
            await _usuarioRepository.ExistsByCorreoInstitucionalEnOtraPersonaAsync(correoInstitucional, cedula);
        var errors = new Dictionary<string, string[]>(
            _validator.GetCreateUniquenessErrors(cedulaUsuario, cedulaEstudiante,
                correoPersonalDuplicado, correoInstitucionalDuplicado));
        if (request.PerfilDocente is not null)
        {
            var profileErrors = await _usuarioRepository.GetCreateProfileErrorsAsync(
                cedula, request.PerfilDocente);
            foreach (var (field, messages) in profileErrors)
                errors[field] = messages;
        }
        return errors;
    }

    public async Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        usuarioExistente.RequireFound("El usuario no existe.");
        _validator.ValidateUpdate(request);

        var usuarioActualizado =
            await _usuarioRepository.UpdateAsync(id, request);

        return usuarioActualizado.RequireFound("El usuario no existe.");
    }

    public async Task<bool> DeleteAsync(
        int id)
    {
        var usuarioExistente = await _usuarioRepository.GetByIdAsync(id);

        usuarioExistente.RequireFound("El usuario no existe.");
        var tienePerfilActivo = await _usuarioRepository.TienePerfilDocenteActivoAsync(id);
        (!tienePerfilActivo).RequireCondition(ErrorCode.Conflict,
            "Desactiva primero el perfil docente del usuario.");
        var tieneAsignacionesActivas = await _usuarioRepository.TieneAsignacionesActivasAsync(id);
        (!tieneAsignacionesActivas).RequireCondition(ErrorCode.Conflict,
            "El usuario tiene asignaciones de revisión activas.");
        var tieneRevisionesPendientes = await _usuarioRepository.TieneRevisionesPendientesAsync(id);
        (!tieneRevisionesPendientes).RequireCondition(ErrorCode.Conflict,
            "El usuario tiene revisiones pendientes por terminar.");
        var eliminado = await _usuarioRepository.DeleteAsync(id);
        eliminado.RequireCondition(ErrorCode.NotFound, "El usuario no existe.");
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _usuarioRepository.ExistsAsync(id);
    }
}
