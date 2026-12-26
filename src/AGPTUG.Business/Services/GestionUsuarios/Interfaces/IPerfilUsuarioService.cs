namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IPerfilUsuarioService
{
    Task<PerfilUsuarioEditResponseDto?> GetByUsuarioIdAsync(UsuarioActor usuario);


    Task<PerfilUsuarioDetailResponseDto?> GetDetailByUsuarioIdAsync(
        UsuarioActor actor,
        int usuarioId);

    Task<bool> UpdateAsync(
        UsuarioActor usuario,
        PerfilUsuarioUpdateRequestDto request);

    Task<bool> UpdatePasswordAsync(
        UsuarioActor usuario,
        PerfilUsuarioPasswordUpdateRequestDto request);
}
