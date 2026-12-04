using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class VersionesPropuestaController : BaseApiController
{
    private readonly IVersionPropuestaService _versionService;

    public VersionesPropuestaController(
        IVersionPropuestaService versionService)
    {
        _versionService = versionService;
    }

    [HttpGet("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> GetAllByPropuesta(int propuestaId)
    {
        var versiones =
            await _versionService.GetAllByPropuestaAsync(propuestaId);

        return Success(versiones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var version = await _versionService.GetByIdAsync(id);

        return Success(version);
    }

    [HttpPost("propuesta/{propuestaId:int}")]
    public async Task<IActionResult> Create(
        int propuestaId,
        VersionPropuestaCreateRequestDto request)
    {
        var version = await _versionService.CreateAsync(
            propuestaId,
            request);

        return SuccessCreate(version);
    }
}
