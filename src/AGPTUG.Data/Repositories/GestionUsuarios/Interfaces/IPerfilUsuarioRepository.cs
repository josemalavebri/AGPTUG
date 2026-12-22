
namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

public interface IPerfilUsuarioRepository
{
    Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(int usuarioId);

    Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        int usuarioId);

    Task<bool> UpdateAsync(
        int usuarioId,
        PerfilUsuarioUpdateRequestDto request);

    Task<bool> UpdatePasswordAsync(
        int usuarioId,
        PerfilUsuarioPasswordUpdateRequestDto request);
}