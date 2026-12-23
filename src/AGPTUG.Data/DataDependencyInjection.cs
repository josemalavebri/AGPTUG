
namespace AGPTUG.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ==========================================
        // INFRAESTRUCTURA
        // ==========================================

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<AGPTUGDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPersistenceService, PersistenceService>();
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();


        // ==========================================
        // AUTENTICACIÓN
        // ==========================================

        services.AddScoped<IAuthRepository, AuthRepository>();

        // ==========================================
        // DASHBOARD
        // ==========================================
        services.AddScoped<IDashboardAcademicoRepository, DashboardAcademicoRepository>();

        // ==========================================
        // GESTIÓN ACADÉMICA
        // ==========================================

        services.AddScoped<IPerfilDocenteRepository, PerfilDocenteRepository>();
        services.AddScoped<IUsuariosRepository, UsuariosRepository>();
        services.AddScoped<IEstudiantesRepository, EstudiantesRepository>();
        services.AddScoped<IRolesRepository, RolesRepository>();
        services.AddScoped<IPropuestasRepository, PropuestasRepository>();
        services.AddScoped<IVersionesPropuestasRepository, VersionesPropuestasRepository>();
        services.AddScoped<IAreasConocimientoRepository, AreasConocimientoRepository>();
        services.AddScoped<ILineasInvestigacionRepository, LineasInvestigacionRepository>();
        services.AddScoped<ICiclosAcademicosRepository, CiclosAcademicosRepository>();
        services.AddScoped<IPilotosRepository, PilotosRepository>();
        services.AddScoped<ITiposTrabajosTitulacionRepository, TiposTrabajosTitulacionRepository>();
        services.AddScoped<IPerfilUsuarioRepository, PerfilUsuarioRepository>();
        // ==========================================
        // REVISIÓN ACADÉMICA
        // ==========================================

        services.AddScoped<IRevisoresRepository, RevisoresRepository>();
        services.AddScoped<IAsignacionesRepository, AsignacionesRepository>();
        services.AddScoped<IRevisionesRepository, RevisionesRepository>();
        services.AddScoped<ISeguimientosRepository, SeguimientosRepository>();


        return services;
    }
}
