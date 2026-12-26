namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.Roles)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class RolesController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IRolesService _rolService;

    public RolesController(IRolesService rolService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _rolService = rolService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _rolService.GetAllAsync(_authenticatedUser.Usuario);

        return Success(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rol = await _rolService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(rol);
    }
}
