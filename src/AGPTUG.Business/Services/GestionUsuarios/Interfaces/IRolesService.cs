namespace AGPTUG.Business.Services.GestionAcademica.Interfaces;

public interface IRolesService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
