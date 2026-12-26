namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IUsuariosService
{
    Task<List<UsuarioListResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<UsuarioDetailResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);

    Task<UsuarioResponseDto?> CreateAsync(UsuarioActor actor,
        UsuarioCreateRequestDto request);

    Task<UsuarioResponseDto?> UpdateAsync(UsuarioActor actor,
        int id,
        UsuarioUpdateRequestDto request);

    Task<bool> DeleteAsync(UsuarioActor actor,
        int id);

    Task<bool> ExistsAsync(int id);
}