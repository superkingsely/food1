using Microsoft.AspNetCore.Http;

// public class SwaggerLoginMiddleware
//     {
//         private readonly RequestDelegate _next;
//         public SwaggerLoginMiddleware(RequestDelegate next)
//         {
//             _next = next;
//         }
    
//         public async Task InvokeAsync(HttpContext context)
//         {
//             if (context.Request.Path.StartsWithSegments("/swagger"))
//             {
//                 if (context.Session.GetString("SwaggerAuthenticated") == "true" || context.Request.Path.StartsWithSegments("/swagger/login"))
//                 {
//                     await _next.Invoke(context).ConfigureAwait(false);
//                     return;
//                 }
//                 else
//                 {
//                     context.Response.Redirect("/swagger/login");
//                     return;
//                 }
//             }
//             else
//             {
//                 await _next.Invoke(context).ConfigureAwait(false);
//             }
//         }
//     }