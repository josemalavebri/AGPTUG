
namespace AGPTUG.Web.Services.Security;

public sealed class CurrentUserAuthorization
    : ICurrentUserAuthorization
{
    private readonly IAuthorizationService _authorizationService;
    private readonly ICurrentHttpContext _currentHttpContext;

    public CurrentUserAuthorization(
        IAuthorizationService authorizationService,
        ICurrentHttpContext currentHttpContext)
    {
        _authorizationService = authorizationService;
        _currentHttpContext = currentHttpContext;
    }

    public async Task<bool> IsAuthorizedAsync(string policy)
    {
        var user = _currentHttpContext.User;

        if (user is null)
            return false;

        var result = await _authorizationService.AuthorizeAsync(
            user,
            policy);

        return result.Succeeded;
    }
}