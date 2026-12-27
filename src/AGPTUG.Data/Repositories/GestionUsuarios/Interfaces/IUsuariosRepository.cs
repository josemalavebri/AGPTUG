
namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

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
    Task<bool> ExistsByCedulaAsync(string cedula);
    Task<bool> ExistsActiveReviewerAsync(int id);
}
