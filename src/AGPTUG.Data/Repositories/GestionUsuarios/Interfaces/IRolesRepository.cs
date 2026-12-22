namespace AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;

public interface IRolesRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
