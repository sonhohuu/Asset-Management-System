namespace RookiePhase2.API.Extensions;

public static class CorsApplicationExtension
{
    public static void UseCorsApplication(this IApplicationBuilder application)
    {
        application.UseCors("Client");
    }
}