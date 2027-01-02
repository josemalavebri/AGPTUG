
namespace AGPTUG.Web;

public static class WebDependencyInjection
{
    public static IServiceCollection AddWeb(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddWebValidation();
        services.AddWebInfrastructure();
        services.AddWebContext();
        services.AddWebAuthentication();
        services.AddWebAuthorization();
        services.AddWebLayout();
        services.AddWebSignalR();
        services.AddWebMvc();

        return services;
    }


    private static IServiceCollection AddWebValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<
            Infrastructure.Validations.Auth.AuthLoginRequestValidator>();
        return services;
    }

    private static IServiceCollection AddWebSignalR(this IServiceCollection services)
    {
        services.AddSignalR();
        return services;
    }

    private static IServiceCollection AddWebInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ExceptionLoggingService>();
        services.AddHttpContextAccessor();

        return services;
    }

    private static IServiceCollection AddWebContext(this IServiceCollection services)
    {
        services.AddScoped<ICurrentHttpContext, CurrentHttpContext>();
        services.AddScoped<IHttpContextUserProvider, HttpContextUserProvider>();
        services.AddScoped<IAuthenticatedUser, AuthenticatedUser>();
        services.AddScoped<ICurrentUserAuthorization, CurrentUserAuthorization>();
        services.AddSingleton<BusquedaCancellationManager>();
        return services;
    }

    private static IServiceCollection AddWebAuthentication(this IServiceCollection services)
    {
        services.AddCookieAuthentication();
        services.AddScoped<ICookieAuthenticationService, CookieAuthenticationService>();
        services.AddScoped<IWebAuthenticationService, WebAuthenticationService>();

        return services;
    }

    private static IServiceCollection AddWebAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AppPolicies.RolInstitucional, policy =>
            {
                policy.RequireRole("Administrador", "Coordinador", "Revisor", "Dev");
            });

            options.AddPolicy(AppPolicies.SoloAdministrador, policy =>
            {
                policy.RequireRole("Administrador", "Dev");
            });

            options.AddPolicy(AppPolicies.AdministradorCoordinador, policy =>
            {
                policy.RequireRole("Administrador", "Coordinador", "Dev");
            });

            options.AddPolicy(AppPolicies.SoloCoordinador, policy =>
            {
                policy.RequireRole("Coordinador", "Dev");
            });

            options.AddPolicy(AppPolicies.SoloRevisor, policy =>
            {
                policy.RequireRole("Revisor", "Dev");
            });

            options.AddPolicy(AppPolicies.AdministradorRevisor, policy =>
            {
                policy.RequireRole("Administrador", "Revisor", "Dev");
            });

            options.AddPolicy(AppPolicies.SoloDesarrollador, policy =>
            {
                policy.RequireRole("Dev");
            });

            options.AddPolicy(AppPolicies.UsuarioAutenticado, policy =>
            {
                policy.RequireAuthenticatedUser();
            });
        });

        return services;
    }

    private static IServiceCollection AddWebLayout(this IServiceCollection services)
    {
        services.AddScoped<ILayoutPageViewModelFactory, LayoutPageViewModelFactory>();
        services.AddScoped<ICurrentRouteService, CurrentRouteService>();

        return services;
    }

    private static IServiceCollection AddWebMvc(this IServiceCollection services)
    {

        services.AddScoped<ValidationModelFilter>();

        services
            .AddControllersWithViews()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition =
                    JsonIgnoreCondition.WhenWritingNull;

                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        return services;
    }

    private static IServiceCollection AddCookieAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;

                options.DefaultSignInScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.Cookie.Name = "AGPTUG.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;

                //Retroalimentar
                options.Cookie.IsEssential = true;

                //Retroalimentar
                options.LoginPath = "/Auth";
                options.AccessDeniedPath = "/Auth/AccessDenied";

                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.SlidingExpiration = true;

                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);

                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status403Forbidden;

                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);

                    return Task.CompletedTask;
                };
            });

        return services;
    }
}
