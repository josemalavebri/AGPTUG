using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AGPTUG.Models.Auth;
using AGPTUG.Web.Controllers.Base;
using AGPTUG.Web.Interfaces;

namespace AGPTUG.Web.Controllers.Api;

public class AuthController : BaseApiController
{
    private readonly IWebAuthenticationService _webAuthenticationService;

    public AuthController(
        IWebAuthenticationService webAuthenticationService)
    {
        _webAuthenticationService = webAuthenticationService;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        AuthUserRequestDto dto)
    {
        var authResponse =
            await _webAuthenticationService.LoginAsync(dto);

        return Success(authResponse);

    }


    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _webAuthenticationService.LogoutAsync();

        return SuccessNoContent();
    }
}