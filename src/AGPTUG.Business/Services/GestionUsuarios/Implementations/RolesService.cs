namespace AGPTUG.Business.Services.GestionUsuarios.Implementations;

public class RolesService : IRolesService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IRolesRepository _rolRepository;
    private readonly IRolesBusinessValidator _validator;

    public RolesService(
        IRolesRepository rolRepository,
        IRolesBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _rolRepository = rolRepository;
        _validator = validator;
    }

    public async Task<List<UsuarioRolResponseDto>> GetAllAsync(UsuarioActor actor)
    {
        _autorizador.Require(actor, Modulo.Roles, Accion.Consultar);
        return await _rolRepository.GetAllAsync();
    }

    public async Task<UsuarioRolResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Roles, Accion.Consultar);
        var rol = await _rolRepository.GetByIdAsync(id);

        _validator.ValidateExists(rol);

        return rol;
    }
}
