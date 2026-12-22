namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IRolesService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
