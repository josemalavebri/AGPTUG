using AGPTUG.Models.Usuarios.Request;
using AGPTUG.Models.Usuarios.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Task<List<UsuarioListResponseDto>> GetAllAsync();

    Task<UsuarioDetailResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto?> CreateAsync(
        UsuarioCreateRequestDto request);

    Task<UsuarioResponseDto?> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request);

    Task<bool> ExistsAsync(int id);
}