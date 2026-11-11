namespace AGPTUG.Web.Services.Layout;

public interface ICurrentRouteService
{
    string GetController();

    string GetAction();
}