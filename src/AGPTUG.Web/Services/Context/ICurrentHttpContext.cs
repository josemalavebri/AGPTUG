namespace AGPTUG.Web.Services.Context;

public interface ICurrentHttpContext
{
    ClaimsPrincipal? User { get; }

    string GetRouteValue(string key);

    Task SignInAsync(
        string scheme,
        ClaimsPrincipal principal,
        AuthenticationProperties properties);

    Task SignOutAsync(string scheme);
}