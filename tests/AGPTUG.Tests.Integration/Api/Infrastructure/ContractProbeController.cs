using System.Security.Claims;
using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
using AGPTUG.Web.Controllers.Base;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Tests.Integration.Api.Infrastructure;

// Registered only by the test factory; never part of the production application.
[Route("api/test-contract")]
public sealed class ContractProbeController : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("session/{role}")]
    public async Task<IActionResult> Session(string role)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, role)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return NoContent();
    }

    [Authorize(Policy = "SoloAdministrador")]
    [HttpGet("admin")]
    public IActionResult Admin() => NoContent();

    [AllowAnonymous]
    [HttpPost("usuario")]
    public IActionResult Usuario(UsuarioCreateRequestDto request) => NoContent();
}
