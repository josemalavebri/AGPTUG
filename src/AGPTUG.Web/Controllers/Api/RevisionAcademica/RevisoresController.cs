
namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Revisores)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class RevisoresController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IRevisoresService _revisorService;

    public RevisoresController(IRevisoresService revisorService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _revisorService = revisorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var revisores = await _revisorService.GetAllAsync(_authenticatedUser.Usuario);

        return Success(revisores);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var revisor = await _revisorService.GetByIdAsync(_authenticatedUser.Usuario, id);

        if (revisor is null)
            return NotFound();

        return Success(revisor);
    }
}
