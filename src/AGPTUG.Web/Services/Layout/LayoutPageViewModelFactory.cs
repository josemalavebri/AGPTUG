namespace AGPTUG.Web.Services.Layout;

public sealed class LayoutPageViewModelFactory
    : ILayoutPageViewModelFactory
{
    private readonly IAuthorizationService _authorizationService;
    private readonly ICurrentRouteService _currentRouteService;
    private readonly ICurrentPrincipal _currentPrincipal;

    public LayoutPageViewModelFactory(
        IAuthorizationService authorizationService,
        ICurrentRouteService currentRouteService,
        ICurrentPrincipal currentPrincipal)
    {
        _authorizationService = authorizationService;
        _currentRouteService = currentRouteService;
        _currentPrincipal = currentPrincipal;
    }

    public async Task<LayoutPageViewModel> CreateForCurrentRequestAsync()
    {
        var user = _currentPrincipal.User;

        return new LayoutPageViewModel
        {
            CurrentController = _currentRouteService.GetController(),
            CurrentAction = _currentRouteService.GetAction(),
            UserName = ObtenerNombreUsuario(user),
            UserRole = ObtenerRolPrincipal(user),
            EsTecnico = await EsTecnicoAutenticadoAsync(user),
            EsSupervisor = await EsSupervisorOAdministradorAsync(user)
        };
    }

    
    private async Task<bool> EsTecnicoAutenticadoAsync(ClaimsPrincipal user)
    {
        var authResult = await _authorizationService.AuthorizeAsync(
            user,
            AppPolicies.UsuarioAutenticado);

        return authResult.Succeeded && user.IsInRole("Tecnico");
    }

    private async Task<bool> EsSupervisorOAdministradorAsync(ClaimsPrincipal user)
    {
        var authResult = await _authorizationService.AuthorizeAsync(
            user,
            AppPolicies.AdministradorOSupervisor);

        return authResult.Succeeded;
    }

    private static string ObtenerNombreUsuario(ClaimsPrincipal user)
    {
        return user.Identity?.Name ?? "Usuario";
    }

    private static string ObtenerRolPrincipal(ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Role) ?? "Usuario";
    }
}