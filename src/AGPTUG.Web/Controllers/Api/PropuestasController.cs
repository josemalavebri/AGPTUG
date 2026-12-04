using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Propuestas.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class PropuestasController : BaseApiController
{
    private readonly IPropuestaService _propuestaService;

    public PropuestasController(IPropuestaService propuestaService)
    {
        _propuestaService = propuestaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PropuestaQueryDto query)
    {
        var propuestas = await _propuestaService.GetAllAsync(query);

        return Success(propuestas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var propuesta = await _propuestaService.GetByIdAsync(id);

        return Success(propuesta);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        PropuestaCreateRequestDto request)
    {
        var propuesta = await _propuestaService.CreateAsync(request);

        return SuccessCreate(propuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        PropuestaUpdateRequestDto request)
    {
        await _propuestaService.UpdateAsync(id, request);

        return SuccessNoContent();
    }
}
