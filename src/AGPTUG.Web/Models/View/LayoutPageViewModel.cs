namespace AGPTUG.Web.Models.View;

public class LayoutPageViewModel
{
    public string CurrentController { get; init; } = string.Empty;
    public string CurrentAction { get; init; } = string.Empty;

    public string UserName { get; init; } = "Usuario";
    public string UserRole { get; init; } = "Usuario";

    public bool EsAdministrador { get; init; }
    public bool EsCoordinador { get; init; }
    public bool EsRevisor { get; init; }
    public bool EsDev { get; init; }

    public bool IsActive(string controller, string action)
    {
        return string.Equals(
                    CurrentController,
                    controller,
                    StringComparison.OrdinalIgnoreCase)
                &&
                string.Equals(
                    CurrentAction,
                    action,
                    StringComparison.OrdinalIgnoreCase);
    }

    public string ActiveClass(string controller, string action)
    {
        return IsActive(controller, action)
            ? "active"
            : string.Empty;
    }

    public string UserInitials =>
        UserName.Length >= 2
            ? UserName[..2]
            : UserName;
}