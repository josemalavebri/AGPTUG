
using System.Text;
using System.Text.Json.Serialization;

using AGPTUG.Web.Authorization;
using AGPTUG.Web.Interfaces;
using AGPTUG.Web.Security;
using AGPTUG.Web.Services;
using AGPTUG.Web.Services.Auth;
using AGPTUG.Web.Services.Context;
using AGPTUG.Web.Services.Layout;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AGPTUG.Web;

public static class WebDependencyInjection
{
    private const string AuthenticationScheme = "ApiBearer";
    private const string JwtCookieName = "AGPTUG.AccessToken";

    public static IServiceCollection AddWebServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Servicios generales
        services.AddSingleton<ExceptionLoggingService>();
        services.AddHttpContextAccessor();

        // Contexto del usuario y de la solicitud
        services.AddScoped<ICurrentHttpContext, CurrentHttpContext>();
        services.AddScoped<ICurrentPrincipal, CurrentPrincipal>();
        services.AddScoped<CurrentUser>();

        // Autenticación
        var apiBaseUrl = configuration["Api:BaseUrl"]
            ?? throw new InvalidOperationException(
                "Api:BaseUrl no está configurado.");

        services.AddHttpClient<IAuthService, AuthService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });

        services.AddScoped<ICookieAuthenticationService, CookieAuthenticationService>();
        services.AddScoped<IWebAuthenticationService, WebAuthenticationService>();

        // Autorización
        services.AddSingleton<
            IAuthorizationMiddlewareResultHandler,
            ApiAuthorizationMiddlewareResultHandler>();

        services.AddAuthorization();

        // Layout y navegación
        services.AddScoped<ILayoutPageViewModelFactory, LayoutPageViewModelFactory>();
        services.AddScoped<ICurrentRouteService, CurrentRouteService>();

        // Validación de JWT
        services.AddWebJwtAuthentication(configuration);

        // MVC y serialización JSON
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

    private static IServiceCollection AddWebJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Jwt:Issuer no está configurado.");

        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Jwt:Audience no está configurado.");

        var secret = configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException(
                "Jwt:SecretKey no está configurado.");

        var keyBytes = Encoding.UTF8.GetBytes(secret);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "La clave JWT debe tener al menos 256 bits.");
        }

        var securityKey = new SymmetricSecurityKey(keyBytes);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AuthenticationScheme;
                options.DefaultChallengeScheme = AuthenticationScheme;
                options.DefaultForbidScheme = AuthenticationScheme;
            })
            .AddJwtBearer(AuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = securityKey,

                        RequireSignedTokens = true,

                        ValidAlgorithms =
                        [
                            SecurityAlgorithms.HmacSha256
                        ],

                        NameClaimType = "sub",
                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };

                // Recuperar JWT desde la cookie HttpOnly
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token =
                            context.Request.Cookies[JwtCookieName];

                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }
}
