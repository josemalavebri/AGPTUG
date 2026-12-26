using AGPTUG.Business.Services.GestionAcademica.Interfaces;
using AGPTUG.Models.GestionUsuarios.Usuarios;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api.GestionUsuarios;

[PermisoModulo(Modulo.PerfilesDocentes)]
[Authorize(Policy = AppPolicies.AdministradorCoordinador)]
public class PerfilDocenteController : BaseApiController
{
    private readonly IAuthenticatedUser _authenticatedUser;
    private readonly IPerfilDocenteService _service;

    public PerfilDocenteController(IPerfilDocenteService service,
        IAuthenticatedUser authenticatedUser)
    {
        _authenticatedUser = authenticatedUser;
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var perfiles = await _service.GetAllAsync(_authenticatedUser.Usuario);

        return Success(perfiles);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var perfil = await _service.GetByIdAsync(_authenticatedUser.Usuario, id);

        if (perfil is null)
            return NotFound();

        return Success(perfil);
    }

    [HttpGet("personas-disponibles")]
    public async Task<IActionResult> GetPersonasDisponibles()
    {
        var personas = await _service.GetPersonasDisponiblesAsync(_authenticatedUser.Usuario);

        return Success(personas);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Create(
        [FromBody] PerfilDocenteCreateRequestDto request)
    {
        var perfil = await _service.CreateAsync(_authenticatedUser.Usuario, request);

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
        var perfil = await _service.UpdateAsync(_authenticatedUser.Usuario, id, request);

        if (perfil is null)
            return NotFound();

        return Success(perfil);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.SoloAdministrador)]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteAsync(_authenticatedUser.Usuario, id);

        if (!eliminado)
            return NotFound();

        return SuccessNoContent();
    }
}
