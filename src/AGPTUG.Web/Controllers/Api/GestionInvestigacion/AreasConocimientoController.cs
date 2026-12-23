namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[Authorize]
public class AreasConocimientoController : BaseApiController
{
    private readonly IAreasConocimientoService _service;

    public AreasConocimientoController(IAreasConocimientoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var areas = await _service.GetAllAsync();
        return Success(areas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var area = await _service.GetByIdAsync(id);
        return Success(area);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        AreaConocimientoCreateRequestDto request)
    {
        var area = await _service.CreateAsync(request);
        return SuccessCreate(area);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        await _service.UpdateAsync(id, request);
        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return SuccessNoContent();
    }
}
