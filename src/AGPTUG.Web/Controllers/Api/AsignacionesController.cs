namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class AsignacionesController : BaseApiController
{
    private readonly IAsignacionService _asignacionService;

    public AsignacionesController(IAsignacionService asignacionService)
    {
        _asignacionService = asignacionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var asignaciones = await _asignacionService.GetAllAsync();

        return Success(asignaciones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asignacion = await _asignacionService.GetByIdAsync(id);

        return Success(asignacion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        AsignacionCreateRequestDto request)
    {
        await _asignacionService.CreateAsync(request);

        return SuccessNoContent();
    }
}
