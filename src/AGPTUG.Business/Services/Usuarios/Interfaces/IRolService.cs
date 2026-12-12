namespace AGPTUG.Business.Services.Usuarios.Interfaces;

public interface IRolService
{
    Task<List<UsuarioRolResponseDto>> GetAllAsync();

    Task<UsuarioRolResponseDto?> GetByIdAsync(int id);
}
