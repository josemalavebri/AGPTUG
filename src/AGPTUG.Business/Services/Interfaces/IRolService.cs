using AGPTUG.Models.Usuarios.Response;

namespace AGPTUG.Business.Services.Interfaces;

public interface IRolService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
