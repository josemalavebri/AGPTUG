namespace AGPTUG.Web.Controllers.Api.GestionInvestigacion;

[PermisoModulo(Modulo.AreasConocimiento)]
[Authorize(Policy = AppPolicies.SoloAdministrador)]
public class AreasConocimientoController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IAreasConocimientoService _service;

    public AreasConocimientoController(IAreasConocimientoService service,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var areas = await _service.GetAllAsync(_authenticatedUser.Usuario);
        return Success(areas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var area = await _service.GetByIdAsync(_authenticatedUser.Usuario, id);
        return Success(area);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        AreaConocimientoCreateRequestDto request)
    {
        var area = await _service.CreateAsync(_authenticatedUser.Usuario, request);
        return SuccessCreate(area);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        AreaConocimientoUpdateRequestDto request)
    {
        await _service.UpdateAsync(_authenticatedUser.Usuario, id, request);
        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(_authenticatedUser.Usuario, id);
        return SuccessNoContent();
    }
}
