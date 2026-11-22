namespace AGPTUG.Web.Infrastructure.Filters;

public class RedirectIfAuthAttribute : TypeFilterAttribute
{
    public RedirectIfAuthAttribute(
        string controller = "Usuario",
        string action = "Revisor")
        : base(typeof(RedirectIfAuthAttributeFilter))
    {
        Arguments = [controller, action];
    }
}