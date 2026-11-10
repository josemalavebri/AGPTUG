using Microsoft.Extensions.DependencyInjection;
using AGPTUG.Business;
using Microsoft.Extensions.Configuration;
namespace AGPTUG.Bootstrapper;

public static class DependencyInjection
{
    public static IServiceCollection AddAGPTUG(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddBusiness();

        return services;
    }
}