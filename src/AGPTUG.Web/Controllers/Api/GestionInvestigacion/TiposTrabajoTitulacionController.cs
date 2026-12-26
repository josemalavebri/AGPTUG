namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[PermisoModulo(Modulo.TiposTrabajosTitulacion)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class TiposTrabajoTitulacionController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly ITiposTrabajosTitulacionService _tipoTrabajoService;

    public TiposTrabajoTitulacionController(
        ITiposTrabajosTitulacionService tipoTrabajoService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _tipoTrabajoService = tipoTrabajoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tipos = await _tipoTrabajoService.GetAllAsync(_authenticatedUser.Usuario);

        return Success(tipos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tipo = await _tipoTrabajoService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(tipo);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        await _tipoTrabajoService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        await _tipoTrabajoService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }
}
