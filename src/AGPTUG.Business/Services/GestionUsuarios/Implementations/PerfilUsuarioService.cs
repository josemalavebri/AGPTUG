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
            .RequireFound("El usuario no existe.");
    }

    public async Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        int usuarioId)
    {
        return (await _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(usuarioId))
            .RequireFound("El usuario no existe.");
    }


    public async Task<bool> UpdateAsync(
        int usuarioId,
        PerfilUsuarioUpdateRequestDto request)
    {
        (await _perfilUsuarioRepository.GetByUsuarioIdAsync(usuarioId))
            .RequireFound("El usuario no existe.");
        var actualizado = await _perfilUsuarioRepository.UpdateAsync(usuarioId, request);
        actualizado.RequireCondition(ErrorCode.InvalidOperation, "No se pudo actualizar el perfil.");
        return true;
    }

    public async Task<bool> UpdatePasswordAsync(
        int usuarioId,
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        (await _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(usuarioId))
            .RequireFound("El usuario no existe.");
        var actualizado = await _perfilUsuarioRepository.UpdatePasswordAsync(usuarioId, request);
        actualizado.RequireCondition(ErrorCode.Validation, "La contraseña actual no es correcta.");
        return true;
    }
}
