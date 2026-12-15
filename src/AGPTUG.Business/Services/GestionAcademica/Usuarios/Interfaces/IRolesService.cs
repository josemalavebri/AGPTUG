namespace AGPTUG.Business.Services.Usuarios.Interfaces;

public interface IRolesService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
