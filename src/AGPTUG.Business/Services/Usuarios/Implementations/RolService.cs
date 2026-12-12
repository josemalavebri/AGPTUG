namespace AGPTUG.Business.Services.Usuarios.Implementations;

public class RolService : IRolService
{
    private readonly IRolRepository _rolRepository;
    private readonly RolBusinessValidator _validator;

    public RolService(
        IRolRepository rolRepository,
        RolBusinessValidator validator)
    {
        _rolRepository = rolRepository;
        _validator = validator;
    }

    public async Task<List<UsuarioRolResponseDto>> GetAllAsync()
    {
        return await _rolRepository.GetAllAsync();
    }

    public async Task<UsuarioRolResponseDto?> GetByIdAsync(int id)
    {
        var rol = await _rolRepository.GetByIdAsync(id);

        _validator.ValidateExists(rol);

        return rol;
    }
}
