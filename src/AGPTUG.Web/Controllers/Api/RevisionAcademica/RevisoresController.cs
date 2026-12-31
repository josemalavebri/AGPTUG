
namespace AGPTUG.Web.Controllers.Api.RevisionAcademica;

[PermisoModulo(Modulo.Revisores)]
[Authorize(Policy = AppPolicies.SoloCoordinador)]
public class RevisoresController : BaseApiController
{
    private readonly IRevisoresService _revisorService;

    public RevisoresController(IRevisoresService revisorService)
    {
        _revisorService = revisorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] OrderQueryDto query)
    {
        var revisores = await _revisorService.GetAllAsync(query);

        return Success(revisores);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var revisor = await _revisorService.GetByIdAsync(id);

        if (revisor is null)
            return NotFound();

        return Success(revisor);
    }
}
