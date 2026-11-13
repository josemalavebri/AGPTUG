
using AGPTUG.Models.Auth;
using AGPTUG.Web.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Web.Controllers;

[ApiController]
[Route("Auth")]
[AllowAnonymous]
public class AuthController(
    IWebAuthenticationService authenticationService) : ControllerBase
{
    private readonly IWebAuthenticationService _authenticationService =
        authenticationService;

    [HttpPost("Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        [FromBody] AuthUserRequestDto dto)
    {
        try
        {
            var user = await _authenticationService.LoginAsync(dto);

            return Ok(new
            {
                data = user
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new
            {
                message = "Credenciales incorrectas."
            });
        }
    }

    [HttpPost("Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authenticationService.LogoutAsync();

        return Ok(new
        {
            message = "Sesión cerrada correctamente."
        });
    }
}
