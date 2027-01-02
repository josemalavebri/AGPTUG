namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;
[Authorize(Policy = AppPolicies.RolInstitucional)]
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
            .GetByUsuarioIdAsync(_authenticatedUser.Usuario.Id);

        return Success(perfil);
    }


    [Authorize(Policy = AppPolicies.AdministradorCoordinador)]
    [HttpGet("detail/{usuarioId:int}")]
    public async Task<IActionResult> GetDetail(int usuarioId)
    {
        var perfil = await _perfilUsuarioService
            .GetDetailByUsuarioIdAsync(usuarioId);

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
            _authenticatedUser.Usuario.Id,
            request);

        return SuccessNoContent();
    }

    // ==========================================
    // CAMBIAR CONTRASEÑA
    // ==========================================

    [HttpPut("password")]
    public async Task<IActionResult> UpdatePassword(
        PerfilUsuarioPasswordUpdateRequestDto request)
    {
        await _perfilUsuarioService.UpdatePasswordAsync(
            _authenticatedUser.Usuario.Id,
            request);

        return SuccessNoContent();
    }
}
