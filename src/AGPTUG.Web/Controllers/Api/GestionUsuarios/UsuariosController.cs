namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.Usuarios)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class UsuariosController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IUsuariosService _usuarioService;

    public UsuariosController(IUsuariosService usuarioService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync(_authenticatedUser.Usuario);

        return Success(usuarios);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var usuario = await _usuarioService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(usuario);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(UsuarioCreateRequestDto request)
    {
        var usuario = await _usuarioService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(usuario);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _usuarioService.DeleteAsync(_authenticatedUser.Usuario, id);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        UsuarioUpdateRequestDto request)
    {
        var usuario = await _usuarioService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return Success(usuario);
    }
}
