namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class PilotosController : BaseApiController
{
    private readonly IPilotoService _pilotoService;

    public PilotosController(IPilotoService pilotoService)
    {
        _pilotoService = pilotoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PilotoQueryDto query)
    {
        var pilotos = await _pilotoService.GetAllAsync(query);

        return Success(pilotos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var piloto = await _pilotoService.GetByIdAsync(id);

        return Success(piloto);
    }

    [HttpGet("coordinacion")]
    public async Task<IActionResult> GetAllCoordinacion()
    {
        var pilotos = await _pilotoService.GetAllCoordinacionAsync();

        return Success(pilotos);
    }

    [HttpGet("coordinacion/{id:int}")]
    public async Task<IActionResult> GetDetailCoordinacion(int id)
    {
        var piloto = await _pilotoService.GetDetailCoordinacionAsync(id);

        return Success(piloto);
    }
    

    [HttpPost]
    public async Task<IActionResult> Create(
        PilotoCreateRequestDto request)
    {
        var piloto = await _pilotoService.CreateAsync(request);

        return SuccessCreate(piloto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        PilotoUpdateRequestDto request)
    {
        await _pilotoService.UpdateAsync(id, request);

        return SuccessNoContent();
    }
}
