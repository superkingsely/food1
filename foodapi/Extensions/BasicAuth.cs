

public static class SwaggerAuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseSwaggerAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SwaggerAuthenticationMiddleware>();
    }
}