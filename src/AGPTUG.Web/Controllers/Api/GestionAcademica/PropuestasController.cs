namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Propuestas)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PropuestasController : BaseApiController
{
    private readonly IPropuestasService _propuestaService;

    public PropuestasController(IPropuestasService propuestaService)
    {
        _propuestaService = propuestaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PropuestaQueryDto query)
    {
        var propuestas = await _propuestaService.GetAllAsync(query);

        return Success(OrderList(propuestas, query.Orden, propuesta => propuesta.FechaRegistro, propuesta => propuesta.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var propuesta = await _propuestaService.GetByIdAsync(id);

        return Success(propuesta);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        PropuestaCreateRequestDto request)
    {
        var propuesta = await _propuestaService.CreateAsync(request);

        return SuccessCreate(propuesta);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        PropuestaUpdateRequestDto request)
    {
        await _propuestaService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _propuestaService.DeleteAsync(id);

        return SuccessNoContent();
    }
}
