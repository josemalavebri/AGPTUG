namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Pilotos)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PilotosController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IPilotosService _pilotoService;

    public PilotosController(IPilotosService pilotoService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _pilotoService = pilotoService;
    }

    [HttpGet("coordinacion")]
    public async Task<IActionResult> GetAll([FromQuery] PilotoQueryDto query)
    {
        var pilotos = await _pilotoService.GetAllAsync(_authenticatedUser.Usuario, query);
        return Success(pilotos);
    }

    [HttpGet("coordinacion/{id:int}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var piloto = await _pilotoService.GetDetailAsync(_authenticatedUser.Usuario, id);
        return Success(piloto);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloCoordinador)]
    public async Task<IActionResult> Create(
        PilotoCreateRequestDto request)
    {
        var piloto = await _pilotoService.CreateAsync(_authenticatedUser.Usuario, request);
        return SuccessCreate(piloto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloCoordinador)]
    public async Task<IActionResult> Update(
        int id,
        PilotoUpdateRequestDto request)
    {
        await _pilotoService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }
}
