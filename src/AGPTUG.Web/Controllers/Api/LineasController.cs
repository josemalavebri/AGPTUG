namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class LineasController : BaseApiController
{
    private readonly ILineaService _lineaService;

    public LineasController(ILineaService lineaService)
    {
        _lineaService = lineaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var lineas = await _lineaService.GetAllAsync();

        return Success(lineas);
    }
}
