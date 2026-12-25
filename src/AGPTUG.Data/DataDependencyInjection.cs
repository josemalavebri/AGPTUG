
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


        // ==========================================
        // AUTENTICACIÓN
        // ==========================================

        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        services.AddScoped<IAuthRepository, AuthRepository>();

        // ==========================================
        // DASHBOARD
        // ==========================================
        services.AddScoped<IDashboardAcademicoRepository, DashboardAcademicoRepository>();

        // ==========================================
        // GESTIÓN DE USUARIOS
        // ==========================================

        services.AddScoped<IPerfilDocenteRepository, PerfilDocenteRepository>();
        services.AddScoped<IPerfilUsuarioRepository, PerfilUsuarioRepository>();
        services.AddScoped<IUsuariosRepository, UsuariosRepository>();
        services.AddScoped<IRolesRepository, RolesRepository>();

        // ==========================================
        // GESTIÓN ACADÉMICA
        // ==========================================

        services.AddScoped<IEstudiantesRepository, EstudiantesRepository>();
        services.AddScoped<IPropuestasRepository, PropuestasRepository>();
        services.AddScoped<IVersionesPropuestasRepository, VersionesPropuestasRepository>();
        services.AddScoped<IAreasConocimientoRepository, AreasConocimientoRepository>();
        services.AddScoped<ILineasInvestigacionRepository, LineasInvestigacionRepository>();
        services.AddScoped<ICiclosAcademicosRepository, CiclosAcademicosRepository>();
        services.AddScoped<IPilotosRepository, PilotosRepository>();
        services.AddScoped<ITiposTrabajosTitulacionRepository, TiposTrabajosTitulacionRepository>();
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
