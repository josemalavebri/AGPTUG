namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.PerfilesDocentes)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PerfilDocenteController : BaseApiController
{
    private readonly IPerfilDocenteService _service;

    public PerfilDocenteController(IPerfilDocenteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] EOrderDirection orden = EOrderDirection.Desc)
    {
        var perfiles = await _service.GetAllAsync();

        return Success(OrderList(perfiles, orden, perfil => perfil.Id, perfil => perfil.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var perfil = await _service.GetByIdAsync(id);

        if (perfil is null)
            return NotFound();

        return Success(perfil);
    }

    [HttpGet("personas-disponibles")]
    public async Task<IActionResult> GetPersonasDisponibles()
    {
        var personas = await _service.GetPersonasDisponiblesAsync();

        return Success(personas);
    }

    [HttpGet("tipos-trabajo-titulacion")]
    public async Task<IActionResult> GetTiposTrabajoTitulacion()
    {
        return Success(await _service.GetTiposTrabajoTitulacionAsync());
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        [FromBody] PerfilDocenteCreateRequestDto request)
    {
        var perfil = await _service.CreateAsync(request);

        if (perfil is null)
            return BadRequest();

        return SuccessCreate(perfil);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] PerfilDocenteUpdateRequestDto request)
    {
        var perfil = await _service.UpdateAsync(id, request);

        if (perfil is null)
            return NotFound();

        return Success(perfil);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteAsync(id);

        if (!eliminado)
            return NotFound();

        return SuccessNoContent();
    }
}
