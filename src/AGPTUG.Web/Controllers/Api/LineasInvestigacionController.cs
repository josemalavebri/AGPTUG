using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Investigacion.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class LineasInvestigacionController : BaseApiController
{
    private readonly ILineaInvestigacionService _lineaService;

    public LineasInvestigacionController(
        ILineaInvestigacionService lineaService)
    {
        _lineaService = lineaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var lineas = await _lineaService.GetAllAsync();

        return Success(lineas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var linea = await _lineaService.GetByIdAsync(id);

        return Success(linea);
    }

    [HttpGet("sublineas/{id:int}")]
    public async Task<IActionResult> GetSublineaById(int id)
    {
        var sublinea = await _lineaService.GetSublineaByIdAsync(id);

        return Success(sublinea);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        LineaInvestigacionCreateRequestDto request)
    {
        var linea = await _lineaService.CreateAsync(request);

        return SuccessCreate(linea);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        LineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateAsync(id, request);

        return SuccessNoContent();
    }

    [HttpPost("sublineas")]
    public async Task<IActionResult> CreateSublinea(
        SublineaInvestigacionCreateRequestDto request)
    {
        var sublinea = await _lineaService.CreateSublineaAsync(request);

        return SuccessCreate(sublinea);
    }

    [HttpPut("sublineas/{id:int}")]
    public async Task<IActionResult> UpdateSublinea(
        int id,
        SublineaInvestigacionUpdateRequestDto request)
    {
        await _lineaService.UpdateSublineaAsync(id, request);

        return SuccessNoContent();
    }
}
