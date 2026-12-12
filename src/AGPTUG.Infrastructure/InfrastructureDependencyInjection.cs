using AGPTUG.Infrastructure.Clients.Implementations;
using AGPTUG.Infrastructure.Clients.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AGPTUG.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var baseUrl = configuration["SimilarityApi:BaseUrl"];

        if (!Uri.TryCreate(
            baseUrl,
            UriKind.Absolute,
            out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "La URL de SimilarityApi no está configurada correctamente.");
        }

        services.AddHttpClient<ISimilitudApiClient, SimilitudApiClient>(
            client =>
            {
                client.BaseAddress = uri;
            });

        return services;
    }
}