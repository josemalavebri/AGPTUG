namespace AGPTUG.Web.Controllers.Api.Herramientas;

[PermisoModulo(Modulo.Herramientas)]
[Authorize]
public class PropuestasHistoricasController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IPropuestasHistoricasService _propuestasService;

    public PropuestasHistoricasController(
        IPropuestasHistoricasService propuestasService,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _propuestasService = propuestasService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var propuestas = await _propuestasService.GetAllAsync(_authenticatedUser.Usuario, page,
            pageSize,
            search);

        return Success(propuestas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var propuesta = await _propuestasService.GetByIdAsync(_authenticatedUser.Usuario, id);

        if (propuesta is null)
            return NotFound();

        return Success(propuesta);
    }
}