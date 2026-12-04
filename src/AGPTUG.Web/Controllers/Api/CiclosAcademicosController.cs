using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.CiclosAcademicos.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class CiclosAcademicosController : BaseApiController
{
    private readonly ICicloAcademicoService _cicloService;

    public CiclosAcademicosController(
        ICicloAcademicoService cicloService)
    {
        _cicloService = cicloService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] CicloAcademicoQueryDto query)
    {
        var ciclos = await _cicloService.GetAllAsync(query);

        return Success(ciclos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ciclo = await _cicloService.GetByIdAsync(id);

        return Success(ciclo);
    }

    [HttpGet("vigente")]
    public async Task<IActionResult> GetVigente()
    {
        var ciclo = await _cicloService.GetVigenteAsync();

        return Success(ciclo);
    }

    [HttpGet("estados")]
    public async Task<IActionResult> GetEstados()
    {
        var estados = await _cicloService.GetEstadosAsync();

        return Success(estados);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CicloAcademicoCreateRequestDto request)
    {
        await _cicloService.CreateAsync(request);

        return SuccessNoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        CicloAcademicoUpdateRequestDto request)
    {
        await _cicloService.UpdateAsync(id, request);

        return SuccessNoContent();
    }
}
