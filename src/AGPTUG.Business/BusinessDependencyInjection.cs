using AGPTUG.Business.Services.Tesis.Interfaces;
using AGPTUG.Business.Services.Tesis.Implementations;

namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services)
    {

        // Auth servicio
        services.AddScoped<IAuthService, AuthService>();

        // Servicios
        services.AddScoped<IUsuariosService, UsuariosService>();
        services.AddScoped<ICiclosAcademicosService, CiclosAcademicosService>();
        services.AddScoped<IEstudiantesService, EstudiantesService>();
        services.AddScoped<ILineaInvestigacionService, LineaInvestigacionService>();
        services.AddScoped<IPilotosService, PilotosService>();
        services.AddScoped<IPropuestasService, PropuestasService>();
        services.AddScoped<IVersionesPropuestasService, VersionesPropuestasService>();
        services.AddScoped<IRevisionesService, RevisionesService>();
        services.AddScoped<IAsignacionesService, AsignacionesService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRolesService, RolesService>();

        services.AddScoped<ITiposTrabajosTitulacionService, TiposTrabajosTitulacionService>();
        services.AddScoped<IRevisoresService, RevisoresService>();
        services.AddScoped<IPilotosService, PilotosService>();
        services.AddScoped<IRevisionesService, RevisionesService>();
        services.AddScoped<IDashboardAcademicoService, DashboardAcademicoService>();
        services.AddScoped<ISeguimientosService, SeguimientosService>();
        services.AddScoped<IPropuestasHistoricasService, PropuestasHistoricasService>();
        services.AddScoped<IPropuestasSimilitudesService, PropuestasSimilitudesService>();

        services.AddScoped<UsuarioBusinessValidator>();
        services.AddScoped<CiclosAcademicosBusinessValidator>();
        services.AddScoped<EstudiantesBusinessValidator>();
        services.AddScoped<LineasInvestigacionesBusinessValidator>();
        services.AddScoped<PilotosBusinessValidator>();
        services.AddScoped<PropuestaBusinessValidator>();
        services.AddScoped<VersionesPropuestasBusinessValidator>();
        services.AddScoped<RevisionesBusinessValidator>();
        services.AddScoped<AsignacionesBusinessValidator>();
        services.AddScoped<AuthBusinessValidator>();
        services.AddScoped<RolesBusinessValidator>();
        services.AddScoped<TiposTrabajosTitulacionBusinessValidator>();

        return services;
    }
}
