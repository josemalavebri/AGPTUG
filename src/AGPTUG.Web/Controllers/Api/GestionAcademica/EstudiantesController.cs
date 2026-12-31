namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Estudiantes)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class EstudiantesController : BaseApiController
{
    private readonly IEstudiantesService _estudianteService;

    public EstudiantesController(IEstudiantesService estudianteService)
    {
        _estudianteService = estudianteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EstudianteQueryDto query)
    {
        var estudiantes = await _estudianteService.GetAllAsync(query);

        return Success(estudiantes);
    }

    [HttpGet("selector")]
    public async Task<IActionResult> GetParaSelector([FromQuery] string? buscar)
    {
        var estudiantes = await _estudianteService.GetParaSelectorAsync(buscar);

        return Success(estudiantes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _estudianteService.GetByIdAsync(id);

        return Success(estudiante);
    }

    [HttpGet("cedula/{cedula}")]
    public async Task<IActionResult> GetByCedula(string cedula)
    {
        var estudiante =
            await _estudianteService.GetByCedulaAsync(cedula);

        return Success(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EstudianteCreateRequestDto request)
    {
        var estudiante = await _estudianteService.CreateAsync(request);

        return SuccessCreate(estudiante);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante =
            await _estudianteService.UpdateAsync(id, request);

        return Success(estudiante);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _estudianteService.DeleteAsync(id);
        return SuccessNoContent();
    }
}
