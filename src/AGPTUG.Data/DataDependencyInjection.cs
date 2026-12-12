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
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEstudianteRepository, EstudianteRepository>();
        services.AddScoped<IPropuestaRepository, PropuestaRepository>();
        services.AddScoped<IAsignacionRepository, AsignacionRepository>();
        services.AddScoped<IRevisionRepository, RevisionRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ICiclosAcademicosRepository, CiclosAcademicosRepository>();
        services.AddScoped<IEstudianteRepository, EstudianteRepository>();
        services.AddScoped<ILineaInvestigacionRepository, LineaInvestigacionRepository>();
        services.AddScoped<IPropuestaRepository, PropuestaRepository>();
        services.AddScoped<IVersionPropuestaRepository, VersionPropuestaRepository>();
        services.AddScoped<IPilotoRepository, PilotoRepository>();
        services.AddScoped<IRevisionRepository, RevisionRepository>();
        services.AddScoped<IAsignacionRepository, AsignacionRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<ITipoTrabajoTitulacionRepository, TipoTrabajoTitulacionRepository>();
        services.AddScoped<IDashboardAcademicoRepository, DashboardAcademicoRepository>();
        services.AddScoped<ISeguimientoRepository, SeguimientoRepository>();
        services.AddScoped<IRevisorRepository, RevisorRepository>();
        services.AddScoped<IPilotoRepository, PilotoRepository>();

        services.AddScoped<IRevisionRepository, RevisionRepository>();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<AGPTUGDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}