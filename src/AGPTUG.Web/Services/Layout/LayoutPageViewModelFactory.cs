namespace AGPTUG.Web.Services.Layout;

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
        var esCoordinador = false;
        var esRevisor = false;

        if (_authenticatedUser.IsAuthenticated)
        {
            esRevisor =
                await _userAuthorization.IsAuthorizedAsync(
                    AppPolicies.UsuarioAutenticado)
                && _authenticatedUser.RolUsuario == Role.Revisor;

            esCoordinador =
                await _userAuthorization.IsAuthorizedAsync(
                    AppPolicies.AdministradorCoordinador);
        }

        return new LayoutPageViewModel
        {
            CurrentController = _currentRouteService.GetController(),
            CurrentAction = _currentRouteService.GetAction(),
            UserName = _authenticatedUser.Nombre,
            UserRole = _authenticatedUser.IsAuthenticated
                ? _authenticatedUser.RolUsuario.ToString()
                : "Usuario",
            EsCoordinador = esCoordinador,
            EsRevisor = esRevisor
        };
    }
}