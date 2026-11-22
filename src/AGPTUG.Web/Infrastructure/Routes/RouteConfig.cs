namespace AGPTUG.Web.Infrastructure.Routes;

public static class RouteConfig
{
    public static void ConfigureRoutes(this IEndpointRouteBuilder app)
    {

        // Ruta convencional predeterminada
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Usuario}/{action=Index}/{id?}")
            .WithStaticAssets();
    }
}
