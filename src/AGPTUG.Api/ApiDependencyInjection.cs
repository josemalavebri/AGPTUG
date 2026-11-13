
using System.Text;
using System.Text.Json.Serialization;
using AGPTUG.Api.Infra.Authorization;
using AGPTUG.Api.Services.Auth;
using AGPTUG.Api.Services.TokenService;
using AGPTUG.Api.Services.User;

using AGPTUG.Shared.Constants;
using AGPTUG.Shared.Enums;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AGPTUG.Api;

public static class ApiDependencyInjection
{
    private const string JwtCookieName = "AGPTUG.AccessToken";

    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApiCore();
        services.AddApiJson();
        services.AddApiValidation();

        services.AddApiAuthentication(configuration);
        services.AddApiAuthorization();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }

    // CORE

    private static IServiceCollection AddApiCore(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<CurrentUserService>();

        services.AddSingleton<
            IAuthorizationMiddlewareResultHandler,
            AuthorizationMiddlewareResultHandler>();

        services.AddControllers();

        return services;
    }

    // JSON

    private static IServiceCollection AddApiJson(
        this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions
                    .DefaultIgnoreCondition =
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

    // VALIDATION

    private static IServiceCollection AddApiValidation(
        this IServiceCollection services)
    {
        // Registro de FluentValidation.

        return services;
    }

    // AUTHENTICATION

    private static IServiceCollection AddApiAuthentication(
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
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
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

                // Extraer JWT desde la cookie compartida.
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

    // AUTHORIZATION

    private static IServiceCollection AddApiAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                AppPolicies.SoloAdministrador,
                policy => policy.RequireRole(
                    Role.Administrador.ToString()));

            options.AddPolicy(
                AppPolicies.AdministradorOSupervisor,
                policy => policy.RequireRole(
                    Role.Administrador.ToString(),
                    Role.Supervisor.ToString()));

            options.AddPolicy(
                AppPolicies.SoloDocente,
                policy => policy.RequireRole(
                    Role.Docente.ToString()));

            options.AddPolicy(
                AppPolicies.UsuarioAutenticado,
                policy => policy.RequireAuthenticatedUser());
        });

        return services;
    }
}
