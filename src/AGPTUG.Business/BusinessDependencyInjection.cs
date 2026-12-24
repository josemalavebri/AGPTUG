using AGPTUG.Business.Services.GestionUsuarios.Implementations;

namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {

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

        services.AddScoped<UsuariosBusinessValidator>();
        services.AddScoped<EstudiantesBusinessValidator>();
        services.AddScoped<AuthBusinessValidator>();
        services.AddScoped<RolesBusinessValidator>();
        services.AddScoped<CiclosAcademicosBusinessValidator>();
        services.AddScoped<TiposTrabajosTitulacionBusinessValidator>();
        services.AddScoped<AreasConocimientoBusinessValidator>();
        services.AddScoped<LineasInvestigacionesBusinessValidator>();
        services.AddScoped<PilotosBusinessValidator>();
        services.AddScoped<PropuestaBusinessValidator>();
        services.AddScoped<VersionesPropuestasBusinessValidator>();
        services.AddScoped<AsignacionesBusinessValidator>();
        services.AddScoped<RevisionesBusinessValidator>();

        return services;
    }
}
