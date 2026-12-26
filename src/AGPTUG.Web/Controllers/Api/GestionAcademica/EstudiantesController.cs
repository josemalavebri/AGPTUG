namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Estudiantes)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class EstudiantesController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IEstudiantesService _estudianteService;

    public EstudiantesController(IEstudiantesService estudianteService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _estudianteService = estudianteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EstudianteQueryDto query)
    {
        var estudiantes = await _estudianteService.GetAllAsync(_authenticatedUser.Usuario, query);

        return Success(estudiantes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _estudianteService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(estudiante);
    }

    [HttpGet("cedula/{cedula}")]
    public async Task<IActionResult> GetByCedula(string cedula)
    {
        var estudiante =
            await _estudianteService.GetByCedulaAsync(_authenticatedUser.Usuario, cedula);

        return Success(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EstudianteCreateRequestDto request)
    {
        var estudiante = await _estudianteService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(estudiante);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante =
            await _estudianteService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return Success(estudiante);
    }
}
