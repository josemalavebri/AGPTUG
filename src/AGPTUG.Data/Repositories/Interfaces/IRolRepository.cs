using AGPTUG.Models.Usuarios.Response;

namespace AGPTUG.Data.Repositories.Interfaces;

public interface IRolRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
