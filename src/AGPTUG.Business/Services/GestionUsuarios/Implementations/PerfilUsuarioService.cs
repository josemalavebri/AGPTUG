
namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class PerfilUsuarioService : IPerfilUsuarioService
{
    private readonly IPerfilUsuarioRepository _perfilUsuarioRepository;

    public PerfilUsuarioService(
        IPerfilUsuarioRepository perfilUsuarioRepository)
    {
        _perfilUsuarioRepository = perfilUsuarioRepository;
    }

    public Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(int usuarioId)
    {
        return _perfilUsuarioRepository.GetByUsuarioIdAsync(usuarioId);
    }

    public Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        int usuarioId)
    {
        return _perfilUsuarioRepository.GetDetailByUsuarioIdAsync(
            usuarioId);
    }


    public Task<bool> UpdateAsync(
        int usuarioId,
        PerfilUsuarioUpdateRequestDto request)
    {
        return _perfilUsuarioRepository.UpdateAsync(usuarioId, request);
    }

    public Task<bool> UpdatePasswordAsync(
        int usuarioId,
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        return _perfilUsuarioRepository.UpdatePasswordAsync(
            usuarioId,
            request);
    }
}
