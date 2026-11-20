namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<RolBusinessValidator>();
        services.AddScoped<UsuarioBusinessValidator>();
        return services;
    }
}