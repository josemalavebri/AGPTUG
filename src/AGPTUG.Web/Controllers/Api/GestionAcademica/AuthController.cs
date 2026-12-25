namespace AGPTUG.Web.Controllers.Api.GestionAcademica;

public class AuthController : BaseApiController
{
    private readonly IWebAuthenticationService _webAuthenticationService;

    public AuthController(IWebAuthenticationService webAuthenticationService)
    {
        _webAuthenticationService = webAuthenticationService;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(AuthLoginRequestDto dto)
    {
        var authResponse =
            await _webAuthenticationService.LoginAsync(dto);

        return Success(authResponse);
    }

    [HttpGet("session")]
    [Authorize]
    public async Task<IActionResult> Session()
    {
        var authentication = await HttpContext.AuthenticateAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
        var expiresUtc = authentication.Properties?.ExpiresUtc;
        if (!authentication.Succeeded || expiresUtc is null)
        {
            return Challenge();
        }

        var remainingMilliseconds = Math.Max(
            0,
            (long)(expiresUtc.Value - DateTimeOffset.UtcNow).TotalMilliseconds);

        Response.Headers.CacheControl = "no-store";
        return Success(new { remainingMilliseconds });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _webAuthenticationService.LogoutAsync();

        return SuccessNoContent();
    }
}
