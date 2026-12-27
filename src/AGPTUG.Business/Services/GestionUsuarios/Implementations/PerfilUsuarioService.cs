
using AGPTUG.Business.Common.Extensions;

namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilUsuarioService : IPerfilUsuarioService
{
    private readonly IPerfilUsuarioRepository _perfilUsuarioRepository;

    public PerfilUsuarioService(
        IPerfilUsuarioRepository perfilUsuarioRepository)
    {
        _perfilUsuarioRepository = perfilUsuarioRepository;
    }

    public async Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(int usuarioId)
    {
        return (await _perfilUsuarioRepository.GetByUsuarioIdAsync(usuarioId))
            .EnsureFound("El usuario no existe.");
    }

    public async Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        int usuarioId)
    {
        return (await _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(usuarioId))
            .EnsureFound("El usuario no existe.");
    }


    public async Task<bool> UpdateAsync(
        int usuarioId,
        PerfilUsuarioUpdateRequestDto request)
    {
        var perfil = (await _perfilUsuarioRepository.GetByUsuarioIdAsync(usuarioId))
            .EnsureFound("El usuario no existe.");
        if (perfil.TienePerfilDocente)
            (!string.IsNullOrWhiteSpace(request.TituloTercerNivel) &&
             request.TipoTrabajoTitulacionId > 0 &&
             request.AreasConocimientoIds?.Count > 0)
                .Ensure(ErrorCode.Validation, "Los datos académicos son obligatorios para un perfil docente.");
        var actualizado = await _perfilUsuarioRepository.UpdateAsync(usuarioId, request);
        actualizado.Ensure(ErrorCode.InvalidOperation, "No se pudo actualizar el perfil.");
        return true;
    }

    public async Task<bool> UpdatePasswordAsync(
        int usuarioId,
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        (await _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(usuarioId))
            .EnsureFound("El usuario no existe.");
        var actualizado = await _perfilUsuarioRepository.UpdatePasswordAsync(usuarioId, request);
        actualizado.Ensure(ErrorCode.Validation, "La contraseña actual no es correcta.");
        return true;
    }
}
