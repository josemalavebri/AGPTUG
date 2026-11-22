using AGPTUG.Web.Services.Security.Auth;

public sealed class LayoutPageViewModelFactory
    : ILayoutPageViewModelFactory
{
    private readonly ICurrentUserAuthorization _userAuthorization;
    private readonly ICurrentRouteService _currentRouteService;
    private readonly IAuthenticatedUser _authenticatedUser;

    public LayoutPageViewModelFactory(
        ICurrentUserAuthorization userAuthorization,
        ICurrentRouteService currentRouteService,
        IAuthenticatedUser authenticatedUser)
    {
        _userAuthorization = userAuthorization;
        _currentRouteService = currentRouteService;
        _authenticatedUser = authenticatedUser;
    }

    public async Task<LayoutPageViewModel> CreateForCurrentRequestAsync()
    {
        var esTecnico = false;
        var esSupervisor = false;

        if (_authenticatedUser.IsAuthenticated)
        {
            esTecnico =
                await _userAuthorization.IsAuthorizedAsync(
                    AppPolicies.UsuarioAutenticado)
                && _authenticatedUser.RolUsuario == Role.Docente;

            esSupervisor =
                await _userAuthorization.IsAuthorizedAsync(
                    AppPolicies.AdministradorOSupervisor);
        }

        return new LayoutPageViewModel
        {
            CurrentController = _currentRouteService.GetController(),
            CurrentAction = _currentRouteService.GetAction(),
            UserName = _authenticatedUser.Nombre,
            UserRole = _authenticatedUser.IsAuthenticated
                ? _authenticatedUser.RolUsuario.ToString()
                : "Usuario",
            EsTecnico = esTecnico,
            EsSupervisor = esSupervisor
        };
    }
}