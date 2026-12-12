namespace AGPTUG.Data.Repositories.Usuarios.Interfaces;

public interface IRolRepository
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
