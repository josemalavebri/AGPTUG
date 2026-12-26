namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.Usuarios)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class UsuariosController : BaseApiController
{
    private readonly IUsuariosService _usuarioService;

    public UsuariosController(IUsuariosService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync();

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
