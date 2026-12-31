namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[PermisoModulo(Modulo.AreasConocimiento)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class AreasConocimientoController : BaseApiController
{
    private readonly IAreasConocimientoService _service;

    public AreasConocimientoController(IAreasConocimientoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EOrderDirection orden = EOrderDirection.Desc)
    {
        var areas = await _service.GetAllAsync();
        return Success(OrderList(areas, orden, area => area.Id, area => area.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var area = await _service.GetByIdAsync(id);
        return Success(area);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        AreaConocimientoCreateRequestDto request)
    {
        var area = await _service.CreateAsync(request);
        return SuccessCreate(area);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        await _service.UpdateAsync(id, request);
        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return SuccessNoContent();
    }
}
