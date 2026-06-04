using Asp.Versioning;
using RookiePhase2.API.Service;
using RookiePhase2.Repositories.Interface;
using RookiePhase2.API.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RookiePhase2.Services.Common.Options;
using System.Text;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Services;
using System.Diagnostics.CodeAnalysis;

namespace RookiePhase2.API;
[ExcludeFromCodeCoverage]
public static class DependencyInjection
{
    public static IServiceCollection AddPresenter(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddApiVersioning(configuration)
            .AddHttpContextAccessor(configuration)
            .AddJwtAuthentication(configuration)
            .AddGlobalExceptionHandler();

    public static IServiceCollection AddApiVersioning(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();

        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    public static IServiceCollection AddHttpContextAccessor(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor()
            .AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                  ?? throw new InvalidOperationException("Missing Jwt settings");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    RoleClaimType = AppClaimTypes.Role,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AppPolicy.AdminOnly, policy =>
                policy.RequireClaim(AppClaimTypes.Role, Role.Admin.ToString()));

            options.AddPolicy(AppPolicy.StaffOnly, policy =>
                policy.RequireClaim(AppClaimTypes.Role, Role.Staff.ToString()));
        });

        return services;
    }

    public static IServiceCollection AddGlobalExceptionHandler(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}