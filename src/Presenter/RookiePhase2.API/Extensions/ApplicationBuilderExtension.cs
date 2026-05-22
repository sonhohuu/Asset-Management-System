using Asp.Versioning.ApiExplorer;

namespace RookiePhase2.API.Extensions;

public static class ApplicationBuilderExtension
{
    public static IApplicationBuilder UseSwaggerWithUi(this IApplicationBuilder application)
    {
        var provider = application.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
        application.UseSwagger();
        application.UseSwaggerUI(options =>
        {
            options.RoutePrefix = "api/swagger";

            foreach (var item in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{item.GroupName}/swagger.json",
                    item.GroupName.ToUpperInvariant()
                );
            }
        });

        return application;
    }
}