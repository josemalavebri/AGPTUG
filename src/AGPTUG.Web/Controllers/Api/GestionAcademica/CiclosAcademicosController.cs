namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.CiclosAcademicos)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class CiclosAcademicosController : BaseApiController
{
    private readonly ICiclosAcademicosService _cicloService;

    public CiclosAcademicosController(
        ICiclosAcademicosService cicloService)
    {
        _cicloService = cicloService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] CicloAcademicoQueryDto query)
    {
        var ciclos = await _cicloService.GetAllAsync(query);

        return Success(OrderList(ciclos, query.Orden, ciclo => ciclo.FechaInicio, ciclo => ciclo.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ciclo = await _cicloService.GetByIdAsync(id);

        return Success(ciclo);
    }

    [HttpGet("vigente")]
    public async Task<IActionResult> GetVigente()
    {
        var ciclo = await _cicloService.GetVigenteAsync();

        return Success(ciclo);
    }

    [HttpGet("estados")]
    public async Task<IActionResult> GetEstados()
    {
        var estados = await _cicloService.GetEstadosAsync();

        return Success(estados);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        CicloAcademicoCreateRequestDto request)
    {
        await _cicloService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
        await _cicloService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _cicloService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return SuccessNoContent();
    }
}
