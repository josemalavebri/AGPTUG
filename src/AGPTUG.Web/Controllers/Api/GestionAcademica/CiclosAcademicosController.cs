namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

[PermisoModulo(Modulo.CiclosAcademicos)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class CiclosAcademicosController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly ICiclosAcademicosService _cicloService;

    public CiclosAcademicosController(
        ICiclosAcademicosService cicloService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _cicloService = cicloService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] CicloAcademicoQueryDto query)
    {
        var ciclos = await _cicloService.GetAllAsync(_authenticatedUser.Usuario, query);

        return Success(ciclos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ciclo = await _cicloService.GetByIdAsync(_authenticatedUser.Usuario, id);

        return Success(ciclo);
    }

    [HttpGet("vigente")]
    public async Task<IActionResult> GetVigente()
    {
        var ciclo = await _cicloService.GetVigenteAsync(_authenticatedUser.Usuario);

        return Success(ciclo);
    }

    [HttpGet("estados")]
    public async Task<IActionResult> GetEstados()
    {
        var estados = await _cicloService.GetEstadosAsync(_authenticatedUser.Usuario);

        return Success(estados);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        CicloAcademicoCreateRequestDto request)
    {
        await _cicloService.CreateAsync(_authenticatedUser.Usuario, request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
        await _cicloService.UpdateAsync(_authenticatedUser.Usuario, id, request);

        return SuccessNoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _cicloService.DeleteAsync(_authenticatedUser.Usuario, id);

        if (!deleted)
            return NotFound();

        return SuccessNoContent();
    }
}
