using System.Text;
using System.Text.Json.Serialization;

using FluentValidation;

//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.AspNetCore.Authorization;

using AGPTUG.Shared.Enums;

using AGPTUG.Api.Authorization;
//using AGPTUG.Api.Constants;
using AGPTUG.Api.Security;
//using AGPTUG.Api.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AGPTUG.Api;

public static class ApiDependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApiCore();
        services.AddApiJson();
        services.AddApiValidation();
        // services.AddApiAuthentication(configuration);
        services.AddApiAuthorization();

        return services;
    }

    // --------------------------------------------------
    // CORE
    // --------------------------------------------------

    private static IServiceCollection AddApiCore(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<CurrentUser>();
        //services.AddScoped<ExceptionLoggingService>();

        services.AddSingleton<
            IAuthorizationMiddlewareResultHandler,
            AuthorizationMiddlewareResultHandler>();

        services.AddControllers();

        return services;
    }

    // --------------------------------------------------
    // JSON
    // --------------------------------------------------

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

        //Revisitar
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        return services;
    }

    // --------------------------------------------------
    // VALIDATION
    // --------------------------------------------------

    private static IServiceCollection AddApiValidation(
        this IServiceCollection services)
    {
        /*  services.AddValidatorsFromAssemblyContaining<
             DtoValidator>();

         services.AddValidatorsFromAssemblyContaining<
             FileUploadValidator>();
  */
        return services;
    }

    // --------------------------------------------------
    // AUTHENTICATION
    // --------------------------------------------------

    /*    private static IServiceCollection AddApiAuthentication(
           this IServiceCollection services,
           IConfiguration configuration)
       {
           var secretKey =
               configuration["Jwt:SecretKey"]
               ?? throw new InvalidOperationException(
                   "La clave JWT no está configurada.");

           services
               .AddAuthentication(
                   JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(
                   JwtBearerDefaults.AuthenticationScheme,
                   options =>
                   {
                       options.TokenValidationParameters =
                           CreateJwtValidationParameters(
                               configuration,
                               secretKey);
                   });

           return services;
       }

       private static TokenValidationParameters
           CreateJwtValidationParameters(
               IConfiguration configuration,
               string secretKey)
       {
           return new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidateAudience = true,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,

               ValidIssuer =
                   configuration["Jwt:Issuer"],

               ValidAudience =
                   configuration["Jwt:Audience"],

               IssuerSigningKey =
                   new SymmetricSecurityKey(
                       Encoding.UTF8.GetBytes(secretKey))
           };
       }
    */
    // --------------------------------------------------
    // AUTHORIZATION
    // --------------------------------------------------

    private static IServiceCollection AddApiAuthorization(
        this IServiceCollection services)
    {
        /* services.AddAuthorization(options =>
        {
            AddPersonalTecnicoPolicy(options);
            AddAdministradorPolicy(options);
            AddTecnicoPolicy(options);
            AddSupervisorPolicy(options);
        }); */

        return services;
    }



    /* private static void AddSupervisorPolicy(
        AuthorizationOptions options)
    {
        options.AddPolicy(
            AppPolicies.SoloSupervisor,
            policy => policy.RequireRole(
                Role.Supervisor.ToString()));
    } */


}