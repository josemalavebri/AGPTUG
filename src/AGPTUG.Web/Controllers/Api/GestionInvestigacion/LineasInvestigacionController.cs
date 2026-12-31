namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[PermisoModulo(Modulo.LineasInvestigacion)]
[Authorize(Policy = AppPolicies.AdministradorRevisor)]
public class LineasInvestigacionController : BaseApiController
{
    private readonly ILineaInvestigacionService _lineaService;

    public LineasInvestigacionController(
        ILineaInvestigacionService lineaService)
    {
        _lineaService = lineaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EOrderDirection orden = EOrderDirection.Desc)
    {
        var lineas = await _lineaService.GetAllAsync();

        return Success(OrderList(lineas, orden, linea => linea.Id, linea => linea.Id));
    }

    [HttpGet("sublineas")]
    public async Task<IActionResult> GetAllSublineas(
        CancellationToken cancellationToken)
    {
        var sublineas = await _lineaService
            .GetAllSublineasAsync(cancellationToken);

        return Success(sublineas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var linea = await _lineaService.GetByIdAsync(id);

        return Success(linea);
    }

    [HttpGet("sublineas/{id:int}")]
    public async Task<IActionResult> GetSublineaById(int id)
    {
        var sublinea = await _lineaService.GetSublineaByIdAsync(id);

        return Success(sublinea);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        LineaInvestigacionCreateRequestDto request)
    {
        var linea = await _lineaService.CreateAsync(request);

        return SuccessCreate(linea);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _lineaService.DeleteAsync(id);

        return SuccessNoContent();
    }

    [HttpPost("sublineas")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> CreateSublinea(
        SublineaInvestigacionCreateRequestDto request)
    {
        var sublinea = await _lineaService.CreateSublineaAsync(request);

        return SuccessCreate(sublinea);
    }

    [HttpPut("sublineas/{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> UpdateSublinea(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateSublineaAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("sublineas/{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> DeleteSublinea(int id)
    {
        await _lineaService.DeleteSublineaAsync(id);

        return SuccessNoContent();
    }
}
