namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[PermisoModulo(Modulo.LineasInvestigacion)]
[Authorize(Policy = AppPolicies.AdministradorRevisor)]
public class LineasInvestigacionController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly ILineaInvestigacionService _lineaService;

    public LineasInvestigacionController(
        ILineaInvestigacionService lineaService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _lineaService = lineaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var lineas = await _lineaService.GetAllAsync(_authenticatedUser.Usuario);

        return Success(lineas);
    }

    [HttpGet("sublineas")]
    public async Task<IActionResult> GetAllSublineas(
        CancellationToken cancellationToken)
    {
        var sublineas = await _lineaService
            .GetAllSublineasAsync(_authenticatedUser.Usuario, cancellationToken);

        return Success(sublineas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var linea = await _lineaService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(linea);
    }

    [HttpGet("sublineas/{id:int}")]
    public async Task<IActionResult> GetSublineaById(int id)
    {
        var sublinea = await _lineaService.GetSublineaByIdAsync(_authenticatedUser.Usuario, id);

        return Success(sublinea);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        LineaInvestigacionCreateRequestDto request)
    {
        var linea = await _lineaService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(linea);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _lineaService.DeleteAsync(_authenticatedUser.Usuario, id);

        return SuccessNoContent();
    }

    [HttpPost("sublineas")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> CreateSublinea(
        SublineaInvestigacionCreateRequestDto request)
    {
        var sublinea = await _lineaService.CreateSublineaAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(sublinea);
    }

    [HttpPut("sublineas/{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> UpdateSublinea(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateSublineaAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }

    [HttpDelete("sublineas/{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> DeleteSublinea(int id)
    {
        await _lineaService.DeleteSublineaAsync(_authenticatedUser.Usuario, id);

        return SuccessNoContent();
    }
}
