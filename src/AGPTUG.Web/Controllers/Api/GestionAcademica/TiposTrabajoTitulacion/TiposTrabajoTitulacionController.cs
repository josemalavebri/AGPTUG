namespace AGPTUG.Web.Controllers.Api.GestionAcademica.TiposTrabajoTitulacion;

[Authorize]
public class TiposTrabajoTitulacionController : BaseApiController
{
    private readonly ITiposTrabajosTitulacionService _tipoTrabajoService;

    public TiposTrabajoTitulacionController(
        ITiposTrabajosTitulacionService tipoTrabajoService)
    {
        _tipoTrabajoService = tipoTrabajoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tipos = await _tipoTrabajoService.GetAllAsync();

        return Success(tipos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tipo = await _tipoTrabajoService.GetByIdAsync(id);

        return Success(tipo);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        TipoTrabajoTitulacionCreateRequestDto request)
    {
        await _tipoTrabajoService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        TipoTrabajoTitulacionUpdateRequestDto request)
    {
        await _tipoTrabajoService.UpdateAsync(id, request);

        return SuccessNoContent();
    }
}
