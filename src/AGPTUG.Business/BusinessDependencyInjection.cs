using AGPTUG.Business.Services.GestionUsuarios.Implementations;

namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {
        services.AddSingleton<IAutorizadorOperaciones, AutorizadorOperaciones>();

        // ==========================================
        // AUTH
        // ==========================================

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRolesService, RolesService>();

        // ==========================================
        // DASHBOARD
        // ==========================================

        services.AddScoped<IDashboardAcademicoService, DashboardAcademicoService>();

        // ==========================================
        // GESTIÓN ACADÉMICA
        // ==========================================

        services.AddScoped<IUsuariosService, UsuariosService>();
        services.AddScoped<IEstudiantesService, EstudiantesService>();
        services.AddScoped<IPerfilDocenteService, PerfilDocenteService>();
        services.AddScoped<ICiclosAcademicosService, CiclosAcademicosService>();
        services.AddScoped<ITiposTrabajosTitulacionService, TiposTrabajosTitulacionService>();
        services.AddScoped<IAreasConocimientoService, AreasConocimientoService>();
        services.AddScoped<ILineaInvestigacionService, LineaInvestigacionService>();
        services.AddScoped<IPropuestasService, PropuestasService>();
        services.AddScoped<IVersionesPropuestasService, VersionesPropuestasService>();
        services.AddScoped<IPilotosService, PilotosService>();
        services.AddScoped<IPropuestasHistoricasService, PropuestasHistoricasService>();
        services.AddScoped<IPerfilUsuarioService, PerfilUsuarioService>();
        services.AddScoped<ISimilitudesService, SimilitudesService>();

        // ==========================================
        // REVISIÓN ACADÉMICA
        // ==========================================

        services.AddScoped<IRevisoresService, RevisoresService>();
        services.AddScoped<IAsignacionesService, AsignacionesService>();
        services.AddScoped<IRevisionesService, RevisionesService>();
        services.AddScoped<ISeguimientosService, SeguimientosService>();

        // ==========================================
        // VALIDADORES DE NEGOCIO
        // ==========================================

        services.AddScoped<IUsuariosBusinessValidator, UsuariosBusinessValidator>();
        services.AddScoped<IEstudiantesBusinessValidator, EstudiantesBusinessValidator>();
        services.AddScoped<IAuthBusinessValidator, AuthBusinessValidator>();
        services.AddScoped<IRolesBusinessValidator, RolesBusinessValidator>();
        services.AddScoped<ICiclosAcademicosBusinessValidator, CiclosAcademicosBusinessValidator>();
        services.AddScoped<ITiposTrabajosTitulacionBusinessValidator, TiposTrabajosTitulacionBusinessValidator>();
        services.AddScoped<IAreasConocimientoBusinessValidator, AreasConocimientoBusinessValidator>();
        services.AddScoped<ILineasInvestigacionesBusinessValidator, LineasInvestigacionesBusinessValidator>();
        services.AddScoped<IPilotosBusinessValidator, PilotosBusinessValidator>();
        services.AddScoped<IPropuestaBusinessValidator, PropuestaBusinessValidator>();
        services.AddScoped<IVersionesPropuestasBusinessValidator, VersionesPropuestasBusinessValidator>();
        services.AddScoped<IAsignacionesBusinessValidator, AsignacionesBusinessValidator>();
        services.AddScoped<IRevisionesBusinessValidator, RevisionesBusinessValidator>();

        return services;
    }
}
