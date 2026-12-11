namespace AGPTUG.Propuestas;

public static class PropuestasDependencyInjection
{
    public static IServiceCollection AddPropuestasServices(
        this IServiceCollection services)
    {

        services.AddScoped<IPropuestasHistoricasRepository, PropuestasHistoricasRepository>();

        return services;
    }
}
