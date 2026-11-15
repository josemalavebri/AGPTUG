namespace AGPTUG.Web.Infrastructure.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RedirectIfAuthAttributeFilterAttribute : ActionFilterAttribute
{
    private readonly string _controller;
    private readonly string _action;

    public RedirectIfAuthAttributeFilterAttribute(
        string controller = "Tickets",
        string action = "Explorador")
    {
        _controller = controller;
        _action = action;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated == true)
        {
            context.Result = new RedirectToActionResult(
                _action,
                _controller,
                null);
        }

        base.OnActionExecuting(context);
    }
}