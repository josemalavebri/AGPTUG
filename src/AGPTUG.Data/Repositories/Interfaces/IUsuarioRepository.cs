using AGPTUG.Models.Usuario.Request;
using AGPTUG.Models.Usuario.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Task<List<UsuarioListResponseDto>> GetAllAsync();

    Task<UsuarioByIdResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto> CreateAsync(
        UsuarioCreateRequestDto request
    );

    Task<bool> UpdateAsync(
        int id,
        UsuarioUpdateRequestDto request
    );

    Task<bool> DeleteAsync(int id);
}