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
        AuthLoginRequestDto dto)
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