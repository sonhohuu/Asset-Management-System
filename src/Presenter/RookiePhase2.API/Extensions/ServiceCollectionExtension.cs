using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

namespace RookiePhase2.API.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddSwaggerGenWithAuth(this IServiceCollection services)
    {
        services.AddSwaggerGen(static o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo()
            {
                Title = "API V1",
                Version = "v1",
            });
            o.SwaggerDoc("v2", new OpenApiInfo()
            {
                Title = "API V2",
                Version = "v2",
            });
            o.CustomSchemaIds(type => type.FullName);
            var securityScheme = new OpenApiSecurityScheme()
            {
                Name = "JWT Authentication",
                Description = "Enter your JWT Token in this field",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                BearerFormat = "JWT"
            };

            o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);

            o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document),
                    new List<string>()
                }
            });
        });
        return services;
    }
}