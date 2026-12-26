namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.Usuarios)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class RolesController : BaseApiController
{
    private readonly IRolesService _rolService;

    public RolesController(IRolesService rolService)
    {
        _rolService = rolService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _rolService.GetAllAsync();

        return Success(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rol = await _rolService.GetByIdAsync(id);

        return Success(rol);
    }
}
