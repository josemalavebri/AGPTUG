using AGPTUG.Web.Services.Security.Auth;

namespace AGPTUG.Web.Infrastructure.Filters;

public class RedirectIfAuthAttributeFilter : ActionFilterAttribute
{
    private readonly IAuthenticatedUser _currentUser;
    private readonly string _controller;
    private readonly string _action;

    public RedirectIfAuthAttributeFilter(
        IAuthenticatedUser currentUser,
        string controller,
        string action)
    {
        _currentUser = currentUser;
        _controller = controller;
        _action = action;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (_currentUser.IsAuthenticated)
        {
            context.Result = new RedirectToActionResult(
                _action,
                _controller,
                null);

            return;
        }

        base.OnActionExecuting(context);
    }
}