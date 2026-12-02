using AGPTUG.Business.Services.Interfaces;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers.Api;

[Authorize]
public class FasesController : BaseApiController
{
    private readonly IFaseService _faseService;

    public FasesController(IFaseService faseService)
    {
        _faseService = faseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var fases = await _faseService.GetAllAsync();

        return Success(fases);
    }
}
