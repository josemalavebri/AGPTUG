namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class RolesService : IRolesService
{
    private readonly IRolesRepository _rolRepository;
    private readonly IRolesBusinessValidator _validator;

    public RolesService(
        IRolesRepository rolRepository,
        IRolesBusinessValidator validator)
    {
        _rolRepository = rolRepository;
        _validator = validator;
    }

    public async Task<List<UsuarioRolResponseDto>> GetAllAsync()
    {
        return await _rolRepository.GetAllAsync();
    }

    public async Task<UsuarioRolResponseDto?> GetByIdAsync(
        int id)
    {
        var rol = await _rolRepository.GetByIdAsync(id);

        _validator.ValidateExists(rol);

        return rol;
    }
}
