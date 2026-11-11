using AGPTUG.Models.Auth;

namespace AGPTUG.Web.Interfaces;

public interface ICookieAuthenticationService
{
    Task SignInAsync(AuthUserDto user);
    Task SignOutAsync();
}
