namespace AGPTUG.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Password hasher
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

        // Auth resitorio
        services.AddScoped<IAuthRepository, AuthRepository>();
        // Persistence servicio
        services.AddScoped<IPersistenceService, PersistenceService>();

        // Repositorios principales
        services.AddScoped<IUsuariosRepository, UsuariosRepository>();
        services.AddScoped<IEstudiantesRepository, EstudiantesRepository>();
        services.AddScoped<IPropuestasRepository, PropuestasRepository>();
        services.AddScoped<IAsignacionesRepository, AsignacionesRepository>();
        services.AddScoped<IRevisionesRepository, RevisionesRepository>();
        services.AddScoped<IUsuariosRepository, UsuariosRepository>();
        services.AddScoped<ICiclosAcademicosRepository, CiclosAcademicosRepository>();
        services.AddScoped<IEstudiantesRepository, EstudiantesRepository>();
        services.AddScoped<ILineasInvestigacionRepository, LineasInvestigacionRepository>();
        services.AddScoped<IPropuestasRepository, PropuestasRepository>();
        services.AddScoped<IVersionesPropuestasRepository, VersionesPropuestasRepository>();
        services.AddScoped<IPilotosRepository, PilotosRepository>();
        services.AddScoped<IRevisionesRepository, RevisionesRepository>();
        services.AddScoped<IAsignacionesRepository, AsignacionesRepository>();
        services.AddScoped<IRolesRepository, RolesRepository>();
        services.AddScoped<ITiposTrabajosTitulacionRepository, TiposTrabajosTitulacionRepository>();
        services.AddScoped<IDashboardAcademicoRepository, DashboardAcademicoRepository>();
        services.AddScoped<ISeguimientosRepository, SeguimientosRepository>();
        services.AddScoped<IRevisoresRepository, RevisoresRepository>();
        services.AddScoped<IPilotosRepository, PilotosRepository>();

        services.AddScoped<IRevisionesRepository, RevisionesRepository>();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<AGPTUGDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}