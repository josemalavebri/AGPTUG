using AGPTUG.Api.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace AGPTUG.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(
    IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] AuthUserRequestDto dto)
    {
        var response = await _authService.LoginAsync(dto);

        return Ok(response);
    }
}