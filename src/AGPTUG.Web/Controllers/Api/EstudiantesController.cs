namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class EstudiantesController : BaseApiController
{
    private readonly IEstudianteService _estudianteService;

    public EstudiantesController(IEstudianteService estudianteService)
    {
        _estudianteService = estudianteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var estudiantes = await _estudianteService.GetAllAsync();

        return Success(estudiantes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _estudianteService.GetByIdAsync(id);

        return Success(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EstudianteCreateRequestDto request)
    {
        await _estudianteService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        EstudianteUpdateRequestDto request)
    {
        await _estudianteService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _estudianteService.DeleteAsync(id);

        return SuccessNoContent();
    }
}
