namespace AGPTUG.Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {
        services.AddScoped<UsuarioService, UsuarioService>();
        return services;
    }
}