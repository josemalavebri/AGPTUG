namespace AGPTUG.Data.PropuestasHistoricas;

public static class DependencyInjection
{
    public static IServiceCollection AddPropuestasServices(
        this IServiceCollection services)
    {
        services.AddDbContext<PropuestasHistoricasDbContext>(
            options => options.UseSqlServer(
                DatabaseConfiguration.ConnectionString));

        services.AddScoped<
            IPropuestasHistoricasRepository,
            PropuestasHistoricasRepository>();

        return services;
    }
}
