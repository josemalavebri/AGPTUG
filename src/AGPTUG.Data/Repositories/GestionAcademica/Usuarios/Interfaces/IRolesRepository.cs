namespace AGPTUG.Data.Repositories.GestionAcademica.Usuarios.Interfaces;

public interface IRolesRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
