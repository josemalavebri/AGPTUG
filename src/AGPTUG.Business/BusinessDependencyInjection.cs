namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services)
    {
        // Servicios
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IEstudianteService, EstudianteService>();
        services.AddScoped<IPropuestaService, PropuestaService>();
        services.AddScoped<IAsignacionService, AsignacionService>();
        services.AddScoped<IRevisionService, RevisionService>();
        services.AddScoped<IFaseRevisionService, FaseRevisionService>();

        // Servicio de autenticación
        services.AddScoped<IAuthService, AuthService>();

        // Servicios de catálogos
        services.AddScoped<IEstadoRevisionService, EstadoRevisionService>();
        services.AddScoped<IFaseService, FaseService>();
        services.AddScoped<ILineaService, LineaService>();
        services.AddScoped<IRolService, RolService>();

        // Validadores de negocio
        services.AddScoped<UsuarioBusinessValidator>();
        services.AddScoped<EstudianteBusinessValidator>();
        services.AddScoped<PropuestaBusinessValidator>();
        services.AddScoped<AsignacionBusinessValidator>();
        services.AddScoped<RevisionBusinessValidator>();
        services.AddScoped<FaseRevisionBusinessValidator>();


        return services;
    }
}
