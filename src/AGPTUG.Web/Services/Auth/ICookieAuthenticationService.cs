using System.Security.Claims;

namespace AGPTUG.Web.Services.Auth;

public interface ICookieAuthenticationService
{
    Task SignInAsync(ClaimsPrincipal principal);
    Task SignOutAsync();
}