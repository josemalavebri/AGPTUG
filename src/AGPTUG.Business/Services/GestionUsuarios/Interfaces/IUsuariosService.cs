namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IUsuariosService
{
    Task<PagedResult<UsuarioListResponseDto>> GetAllAsync(UsuarioQueryDto query);

    Task<UsuarioDetailResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto?> CreateAsync(UsuarioCreateRequestDto request);

    Task<UsuarioResponseDto?> UpdateAsync(int id,
        UsuarioUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}
