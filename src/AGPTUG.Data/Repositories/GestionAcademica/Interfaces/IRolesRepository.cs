namespace AGPTUG.Data.Repositories.GestionAcademica.Interfaces;

public interface IRolesRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
