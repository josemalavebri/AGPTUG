namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class EstadosRevisionesController : BaseApiController
{
    private readonly IEstadoRevisionService _estadoRevisionService;

    public EstadosRevisionesController(
        IEstadoRevisionService estadoRevisionService)
    {
        _estadoRevisionService = estadoRevisionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var estados = await _estadoRevisionService.GetAllAsync();

        return Success(estados);
    }
}
