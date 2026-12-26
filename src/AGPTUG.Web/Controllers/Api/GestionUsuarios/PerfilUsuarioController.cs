namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.PerfilPropio)]
[Authorize]
public class PerfilusuarioController : BaseApiController
{
    private readonly IPerfilUsuarioService _perfilUsuarioService;
    private readonly IAuthenticatedUser _authenticatedUser;

    public PerfilusuarioController(
        IPerfilUsuarioService perfilUsuarioService,
        IAuthenticatedUser authenticatedUser)
    {
        _perfilUsuarioService = perfilUsuarioService;
        _authenticatedUser = authenticatedUser;
    }

    // ==========================================
    // CONSULTAR PERFIL
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var perfil = await _perfilUsuarioService
            .GetByUsuarioIdAsync(_authenticatedUser.Usuario);

        return Success(perfil);
    }


    [Authorize(Policy = AppPolicies.AdministradorCoordinador)]
    [HttpGet("detail/{usuarioId:int}")]
    public async Task<IActionResult> GetDetail(int usuarioId)
    {
        var perfil = await _perfilUsuarioService
            .GetDetailByUsuarioIdAsync(_authenticatedUser.Usuario, usuarioId);

        if (perfil is null)
            return NotFound();

        return Success(perfil);
    }


    // ==========================================
    // ACTUALIZAR PERFIL
    // ==========================================

    [HttpPut]
    public async Task<IActionResult> UpdateProfile(
        PerfilUsuarioUpdateRequestDto request)
    {
        await _perfilUsuarioService.UpdateAsync(
            _authenticatedUser.Usuario,
            request);

        return SuccessNoContent();
    }

    // ==========================================
    // CAMBIAR CONTRASEÑA
    // ==========================================

    [HttpPut("password")]
    [PermisoAccion(Accion.CambiarContrasena)]
    public async Task<IActionResult> UpdatePassword(
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        await _perfilUsuarioService.UpdatePasswordAsync(
            _authenticatedUser.Usuario,
            request);

        return SuccessNoContent();
    }
}
