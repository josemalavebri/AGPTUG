
namespace AGPTUG.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddDataServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {

        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        services.AddScoped<IPersistenceService, PersistenceService>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

        // Repositorios principales
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEstudianteRepository, EstudianteRepository>();
        services.AddScoped<IPropuestaRepository, PropuestaRepository>();
        services.AddScoped<IAsignacionRepository, AsignacionRepository>();
        services.AddScoped<IRevisionRepository, RevisionRepository>();

        // Fases de revisión
        services.AddScoped<IFaseRevisionRepository, FaseRevisionRepository>();

        // Catálogos
        services.AddScoped<IEstadoRevisionRepository, EstadoRevisionRepository>();
        services.AddScoped<IFaseRepository, FaseRepository>();
        services.AddScoped<ILineaRepository, LineaRepository>();
        services.AddScoped<IRolRepository, RolRepository>();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<AGPTUGDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}