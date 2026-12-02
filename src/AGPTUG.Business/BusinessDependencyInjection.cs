namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<UsuarioBusinessValidator>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IAsignacionService, AsignacionService>();
        services.AddScoped<IRevisionService, RevisionService>();

        services.AddScoped<AsignacionBusinessValidator>();
        services.AddScoped<RevisionBusinessValidator>();

        services.AddScoped<IFaseRevisionService, FaseRevisionService>();
        services.AddScoped<IEstadoRevisionService, EstadoRevisionService>();
        services.AddScoped<IFaseService, FaseService>();
        services.AddScoped<ILineaService, LineaService>();

        services.AddScoped<FaseRevisionBusinessValidator>();


        return services;
    }
}