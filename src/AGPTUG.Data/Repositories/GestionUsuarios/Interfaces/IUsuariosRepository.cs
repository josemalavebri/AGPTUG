
namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IUsuariosRepository
{
    Task<List<UsuarioListResponseDto>> GetAllAsync();

    Task<UsuarioDetailResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request);

    Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}