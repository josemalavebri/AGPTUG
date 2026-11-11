using Microsoft.AspNetCore.Authorization;
using AGPTUG.Web.Constants;
using AGPTUG.Web.Models.View;
using AGPTUG.Web.Security;
using System.Security.Claims;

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

    public async Task<LayoutPageViewModel> CreateAsync()
    {
        var user = _currentPrincipal.User;

        var esTecnico =
            (await _authorizationService.AuthorizeAsync(
                user,
                AppPolicies.SoloTecnico))
            .Succeeded;

        var esSupervisor =
            (await _authorizationService.AuthorizeAsync(
                user,
                AppPolicies.SoloSupervisor))
            .Succeeded;

        return new LayoutPageViewModel
        {
            CurrentController =
                _currentRouteService.GetController(),

            CurrentAction =
                _currentRouteService.GetAction(),

            UserName =
                user.Identity?.Name
                ?? "Usuario",

            UserRole =
                user.FindFirstValue(ClaimTypes.Role)
                ?? "Usuario",

            EsTecnico = esTecnico,

            EsSupervisor = esSupervisor
        };
    }
}