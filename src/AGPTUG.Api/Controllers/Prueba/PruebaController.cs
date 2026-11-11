using AGPTUG.Api.Controllers.Base;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Api.Controllers.Prueba;

public class PruebaController : BaseController
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

}