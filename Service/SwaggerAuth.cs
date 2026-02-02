using Microsoft.AspNetCore.Http;

public class SwaggerAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public SwaggerAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    //auth header based middleware
//    public async Task InvokeAsync(HttpContext context)
//     {
//         if (IsSwaggerUrl(context.Request.Path))
//         {
//             // Check for header or query parameter
//             string authHeader = context.Request.Headers["Swagger-Auth"];
//             string authQuery = context.Request.Query["auth"];
            
//             bool isAuthenticated = (!string.IsNullOrEmpty(authHeader) && authHeader == "true") || 
//                                 (!string.IsNullOrEmpty(authQuery) && authQuery == "true");

//             if (!isAuthenticated)
//             {
//                 // Redirect to login page
//                 context.Response.Redirect("/swagger-login.html");
//                 return;
//             }
//         }

//         await _next(context);
//     }

    //cookie based auth
    public async Task InvokeAsync(HttpContext context)
    {
        if (IsSwaggerUrl(context.Request.Path))
        {
            // Check for auth cookie
            bool isAuthenticated = context.Request.Cookies.TryGetValue("SwaggerAuth", out string value) && value == "true";

            if (!isAuthenticated)
            {
                // Redirect to login page
                context.Response.Redirect("/swagger-login.html");
                return;
            }
        }

        await _next(context);
    }

    private bool IsSwaggerUrl(PathString path)
    {
        return path.StartsWithSegments("/swagger") && !path.Value.Contains("swagger-login");
    }
}