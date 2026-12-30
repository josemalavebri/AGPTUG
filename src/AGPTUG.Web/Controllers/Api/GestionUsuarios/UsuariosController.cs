namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.Usuarios)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class UsuariosController : BaseApiController
{
    private readonly IUsuariosService _usuarioService;
    private readonly IRolesService _rolesService;

    public UsuariosController(IUsuariosService usuarioService, IRolesService rolesService)
    {
        _usuarioService = usuarioService;
        _rolesService = rolesService;
    }

    [HttpGet("roles-disponibles")]
    public async Task<IActionResult> GetRolesDisponibles()
    {
        return Success(await _rolesService.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] UsuarioQueryDto query)
    {
        var usuarios = await _usuarioService.GetAllAsync(query);

        return Success(usuarios);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var usuario = await _usuarioService.GetByIdAsync(id);

        return Success(usuario);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(UsuarioCreateRequestDto request)
    {
        var usuario = await _usuarioService.CreateAsync(request);

        return SuccessCreate(usuario);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _usuarioService.DeleteAsync(id);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _usuarioService.UpdateAsync(id, request);

        return Success(usuario);
    }
}
