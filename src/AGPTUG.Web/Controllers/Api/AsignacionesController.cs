using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Asignaciones.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class AsignacionesController : BaseApiController
{
    private readonly IAsignacionService _asignacionService;

    public AsignacionesController(
        IAsignacionService asignacionService)
    {
        _asignacionService = asignacionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] AsignacionQueryDto query)
    {
        var asignaciones = await _asignacionService.GetAllAsync(query);

        return Success(asignaciones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asignacion = await _asignacionService.GetByIdAsync(id);

        return Success(asignacion);
    }

    [HttpGet("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> GetByPropuesta(int propuestaId)
    {
        var asignacion =
            await _asignacionService.GetByPropuestaAsync(propuestaId);

        return Success(asignacion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        AsignacionCreateRequestDto request)
    {
        var asignacion = await _asignacionService.CreateAsync(request);

        return SuccessCreate(asignacion);
    }
}
