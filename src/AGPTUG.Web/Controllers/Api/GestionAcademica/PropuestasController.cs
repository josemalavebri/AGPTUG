namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.Propuestas)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PropuestasController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IPropuestasService _propuestaService;

    public PropuestasController(IPropuestasService propuestaService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _propuestaService = propuestaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PropuestaQueryDto query)
    {
        var propuestas = await _propuestaService.GetAllAsync(_authenticatedUser.Usuario, query);

        return Success(propuestas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var propuesta = await _propuestaService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(propuesta);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        PropuestaCreateRequestDto request)
    {
        var propuesta = await _propuestaService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessCreate(propuesta);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        PropuestaUpdateRequestDto request)
    {
        await _propuestaService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _propuestaService.DeleteAsync(_authenticatedUser.Usuario, id);

        return SuccessNoContent();
    }
}
