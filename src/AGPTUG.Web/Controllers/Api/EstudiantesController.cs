using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Models.Estudiantes.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class EstudiantesController : BaseApiController
{
    private readonly IEstudianteService _estudianteService;

    public EstudiantesController(IEstudianteService estudianteService)
    {
        _estudianteService = estudianteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] EstudianteQueryDto query)
    {
        var estudiantes = await _estudianteService.GetAllAsync(query);

        return Success(estudiantes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _estudianteService.GetByIdAsync(id);

        return Success(estudiante);
    }

    [HttpGet("cedula/{cedula}")]
    public async Task<IActionResult> GetByCedula(string cedula)
    {
        var estudiante =
            await _estudianteService.GetByCedulaAsync(cedula);

        return Success(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EstudianteCreateRequestDto request)
    {
        var estudiante = await _estudianteService.CreateAsync(request);

        return SuccessCreate(estudiante);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        EstudianteUpdateRequestDto request)
    {
        var estudiante =
            await _estudianteService.UpdateAsync(id, request);

        return Success(estudiante);
    }
}
