namespace AGPTUG.Web.Controllers.Api.Herramientas;

[PermisoModulo(Modulo.Herramientas)]
[Authorize]
public class PropuestasHistoricasController : BaseApiController
{
    private readonly IPropuestasHistoricasService _propuestasService;

    public PropuestasHistoricasController(
        IPropuestasHistoricasService propuestasService)
    {
        _propuestasService = propuestasService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] EOrderDirection orden = EOrderDirection.Desc)
    {
        var propuestas = await _propuestasService.GetAllAsync(page,
            pageSize,
            search, orden);

        return Success(propuestas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var propuesta = await _propuestasService.GetByIdAsync(id);

        if (propuesta is null)
            return NotFound();

        return Success(propuesta);
    }
}
