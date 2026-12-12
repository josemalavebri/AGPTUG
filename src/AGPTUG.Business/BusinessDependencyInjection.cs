using AGPTUG.Business.Services.Tesis.Interfaces;
using AGPTUG.Business.Services.Tesis.Implementations;
using AGPTUG.Business.Mapper;

namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services)
    {

        // Auth servicio
        services.AddScoped<IAuthService, AuthService>();

        // Servicios
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<ICiclosAcademicosService, CiclosAcademicosService>();
        services.AddScoped<IEstudianteService, EstudianteService>();
        services.AddScoped<ILineaInvestigacionService, LineaInvestigacionService>();
        services.AddScoped<IPilotoService, PilotoService>();
        services.AddScoped<IPropuestaService, PropuestaService>();
        services.AddScoped<IVersionPropuestaService, VersionPropuestaService>();
        services.AddScoped<IRevisionService, RevisionService>();
        services.AddScoped<IAsignacionService, AsignacionService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<ITipoTrabajoTitulacionService, TipoTrabajoTitulacionService>();
        services.AddScoped<IRevisorService, RevisorService>();
        services.AddScoped<IPilotoService, PilotoService>();
        services.AddScoped<IRevisionService, RevisionService>();
        services.AddScoped<IDashboardAcademicoService, DashboardAcademicoService>();
        services.AddScoped<ISeguimientoService, SeguimientoService>();
        services.AddScoped<IPropuestasHistoricasService, PropuestasHistoricasService>();
        services.AddScoped<ITesisService, TesisService>();

        services.AddScoped<UsuarioBusinessValidator>();
        services.AddScoped<CicloAcademicoBusinessValidator>();
        services.AddScoped<EstudianteBusinessValidator>();
        services.AddScoped<LineaInvestigacionBusinessValidator>();
        services.AddScoped<PilotoBusinessValidator>();
        services.AddScoped<PropuestaBusinessValidator>();
        services.AddScoped<VersionPropuestaBusinessValidator>();
        services.AddScoped<RevisionBusinessValidator>();
        services.AddScoped<AsignacionBusinessValidator>();
        services.AddScoped<AuthBusinessValidator>();
        services.AddScoped<RolBusinessValidator>();
        services.AddScoped<TipoTrabajoTitulacionBusinessValidator>();

        return services;
    }
}
