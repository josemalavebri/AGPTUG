namespace AGPTUG.Business.Services.Interfaces;

public interface IUsuarioService
{
    Task<List<UsuarioListResponseDto>> GetAllAsync();

    Task<UsuarioByIdResponseDto?> GetByIdAsync(int id);

    Task<UsuarioResponseDto> CreateAsync(
        UsuarioCreateRequestDto request);

    Task UpdateAsync(int id, UsuarioUpdateRequestDto request);

    Task DeleteAsync(int id);
}