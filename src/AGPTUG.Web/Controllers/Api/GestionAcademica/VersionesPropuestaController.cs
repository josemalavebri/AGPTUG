namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.VersionesPropuestas)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class VersionesPropuestaController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IVersionesPropuestasService _versionService;

    public VersionesPropuestaController(
        IVersionesPropuestasService versionService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _versionService = versionService;
    }

    [HttpGet("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> GetAllByPropuesta(int propuestaId)
    {
        var versiones =
            await _versionService.GetAllByPropuestaAsync(_authenticatedUser.Usuario, propuestaId);

        return Success(versiones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var version = await _versionService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(version);
    }

    [HttpPost("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> Create(
        int propuestaId,
        VersionPropuestaCreateRequestDto request)
    {
        var version = await _versionService.CreateAsync(_authenticatedUser.Usuario, propuestaId,
            request);

        return SuccessCreate(version);
    }
}
