namespace AGPTUG.Business.Services.GestionUsuarios.Interfaces;

public interface IRolesService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync(UsuarioActor actor);

    Task<UsuarioRolResponseDto?> GetByIdAsync(UsuarioActor actor,
        int id);
}
