namespace AGPTUG.Data.Repositories.Usuarios.Interfaces;

public interface IRolesRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
