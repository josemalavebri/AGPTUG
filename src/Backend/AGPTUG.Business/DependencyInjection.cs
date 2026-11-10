using Microsoft.Extensions.DependencyInjection;

namespace AGPTUG.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {
        /*  services.AddScoped<IService, Service>();
  */
        /*  services.AddScoped(typeof(AppLogger<>));

         services.AddAutoMapper(cfg =>
         {
             cfg.AddProfile<PersistenceProfile>();
         }); */

        return services;
    }
}