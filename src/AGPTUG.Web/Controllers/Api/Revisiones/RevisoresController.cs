
namespace AGPTUG.Web.Controllers.Api.Revisiones;

[Authorize]
public class RevisoresController : BaseApiController
{
    private readonly IRevisorService _revisorService;

    public RevisoresController(IRevisorService revisorService)
    {
        _revisorService = revisorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var revisores = await _revisorService.GetAllAsync();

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
