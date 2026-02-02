// // // // // // using Microsoft.AspNetCore.Mvc;
// // // // // // using Microsoft.AspNetCore.Mvc.Filters;
// // // // // // using Microsoft.Extensions.Configuration;
// // // // // // using Microsoft.Extensions.Logging;
// // // // // // using System;
// // // // // // using System.Net;
// // // // // // using System.Net.Http.Headers;
// // // // // // using System.Text;

// // // // // // public class BasicAuthFilter : IAuthorizationFilter
// // // // // // {
// // // // // //     private readonly ILogger<BasicAuthFilter> _logger;
// // // // // //     private readonly string _username;
// // // // // //     private readonly string _password;

// // // // // //     public BasicAuthFilter(IConfiguration configuration,ILogger<BasicAuthFilter> logger)
// // // // // //     {
// // // // // //         _logger = logger;
// // // // // //         _username = configuration["BasicAuth:BasicAuth:Username"];
// // // // // //         _password = configuration["BasicAuth:BasicAuth:Password"];
// // // // // //     }

// // // // // //     public void OnAuthorization(AuthorizationFilterContext context)
// // // // // //     {
// // // // // //         _logger.LogInformation("Authorization filter executing...");

// // // // // //         if (!TryGetAuthHeaderValue(context, out var authHeader))
// // // // // //         {
// // // // // //             _logger.LogWarning("No Authorization header found");
// // // // // //             SetUnauthorizedResponse(context);
// // // // // //             return;
// // // // // //         }

// // // // // //         _logger.LogInformation("Auth header: {AuthHeader}", authHeader);

// // // // // //         var authHeaderVal = AuthenticationHeaderValue.Parse(authHeader);

// // // // // //         // Check if Basic auth scheme
// // // // // //         if (!"Basic".Equals(authHeaderVal.Scheme, StringComparison.OrdinalIgnoreCase))
// // // // // //         {_logger.LogWarning("fail 2");
// // // // // //             SetUnauthorizedResponse(context);
// // // // // //             return;
// // // // // //         }

// // // // // //         var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeaderVal.Parameter)).Split(':');
// // // // // //         var username = credentials[0];
// // // // // //         var password = credentials[1];

// // // // // //         // Validate credentials
// // // // // //         if (!IsValidCredentials(username, password))
// // // // // //         {_logger.LogWarning("fail 3");
// // // // // //             SetUnauthorizedResponse(context);
// // // // // //             return;
// // // // // //         }
// // // // // //     }
// // // // // //     private bool TryGetAuthHeaderValue(AuthorizationFilterContext context, out string headerValue)
// // // // // //     {
// // // // // //         headerValue = null;

// // // // // //         if (!context.HttpContext.Request.Headers.TryGetValue("X-Basic-Authorization", out var values))
// // // // // //         {
// // // // // //             return false;
// // // // // //         }

// // // // // //         headerValue = values.FirstOrDefault();
// // // // // //         return !string.IsNullOrEmpty(headerValue);
// // // // // //     }

// // // // // //     // private bool TryGetAuthHeaderValue(AuthorizationFilterContext context, out string headerValue)
// // // // // //     // {
// // // // // //     //     headerValue = null;

// // // // // //     //     if (!context.HttpContext.Request.Headers.TryGetValue("Authorization", out var values))
// // // // // //     //     {
// // // // // //     //         return false;
// // // // // //     //     }

// // // // // //     //     headerValue = values.ToString();
// // // // // //     //     return !string.IsNullOrEmpty(headerValue);
// // // // // //     // }

// // // // // //     private void SetUnauthorizedResponse(AuthorizationFilterContext context)
// // // // // //     {
// // // // // //         // Return 401 and WWW-Authenticate header
// // // // // //          context.HttpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"X-Basic-Authorization\"";
// // // // // //         context.Result = new UnauthorizedResult();
// // // // // //     }

// // // // // //     private bool IsValidCredentials(string username, string password)
// // // // // //     {
// // // // // //         return username == _username && password == _password;
// // // // // //     }
// // // // // // }

// // // // // using Microsoft.AspNetCore.Mvc;
// // // // // using Microsoft.AspNetCore.Mvc.Filters;
// // // // // using Microsoft.Extensions.Configuration;
// // // // // using Microsoft.Extensions.Logging;
// // // // // using System;
// // // // // using System.Net.Http.Headers;
// // // // // using System.Text;

// // // // // public class BasicAuthFilter : IAuthorizationFilter
// // // // // {
// // // // //     private readonly ILogger<BasicAuthFilter> _logger;
// // // // //     private readonly string _username;
// // // // //     private readonly string _password;

// // // // //     public BasicAuthFilter(IConfiguration configuration, ILogger<BasicAuthFilter> logger)
// // // // //     {
// // // // //         _logger = logger;
// // // // //         _username = configuration["BasicAuth:BasicAuth:username"];
// // // // //         _password = configuration["BasicAuth:BasicAuth:password"];
// // // // //     }

// // // // //     public void OnAuthorization(AuthorizationFilterContext context)
// // // // //     {
// // // // //         _logger.LogInformation("BasicAuthFilter executing...");

// // // // //         if (!TryGetAuthHeaderValue(context, out var authHeader))
// // // // //         {
// // // // //             _logger.LogWarning("No X-Basic-Authorization header found");
// // // // //             SetUnauthorizedResponse(context);
// // // // //             return;
// // // // //         }

// // // // //         _logger.LogInformation("X-Basic-Authorization header: {AuthHeader}", authHeader);

// // // // //         if (!AuthenticationHeaderValue.TryParse(authHeader, out var authHeaderVal))
// // // // //         {
// // // // //             _logger.LogWarning("Invalid X-Basic-Authorization header format");
// // // // //             SetUnauthorizedResponse(context);
// // // // //             return;
// // // // //         }

// // // // //         // Check if Basic auth scheme
// // // // //         if (!"Basic".Equals(authHeaderVal.Scheme, StringComparison.OrdinalIgnoreCase))
// // // // //         {
// // // // //             _logger.LogWarning("X-Basic-Authorization scheme is not Basic");
// // // // //             SetUnauthorizedResponse(context);
// // // // //             return;
// // // // //         }

// // // // //         try
// // // // //         {
// // // // //             var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeaderVal.Parameter)).Split(':');
// // // // //             if (credentials.Length != 2)
// // // // //             {
// // // // //                 _logger.LogWarning("Invalid Basic Auth credential format");
// // // // //                 SetUnauthorizedResponse(context);
// // // // //                 return;
// // // // //             }

// // // // //             var username = credentials[0];
// // // // //             var password = credentials[1];

// // // // //             // Validate credentials
// // // // //             if (!IsValidCredentials(username, password))
// // // // //             {
// // // // //                 _logger.LogWarning("Invalid Basic Auth credentials");
// // // // //                 SetUnauthorizedResponse(context);
// // // // //                 return;
// // // // //             }

// // // // //             _logger.LogInformation("Basic Auth credentials validated successfully");
// // // // //         }
// // // // //         catch (Exception ex)
// // // // //         {
// // // // //             _logger.LogError(ex, "Error processing Basic Auth credentials");
// // // // //             SetUnauthorizedResponse(context);
// // // // //             return;
// // // // //         }
// // // // //     }

// // // // //     private bool TryGetAuthHeaderValue(AuthorizationFilterContext context, out string headerValue)
// // // // //     {
// // // // //         headerValue = null;
// // // // //         _logger.LogInformation("Request Headers: {Headers}", string.Join(", ", context.HttpContext.Request.Headers.Select(h => $"{h.Key}: {h.Value}")));

// // // // //         if (!context.HttpContext.Request.Headers.TryGetValue("X-Basic-Authorization", out var values))
// // // // //         {
// // // // //             return false;
// // // // //         }

// // // // //         headerValue = values.FirstOrDefault();
// // // // //         return !string.IsNullOrEmpty(headerValue);
// // // // //     }

// // // // //     private void SetUnauthorizedResponse(AuthorizationFilterContext context)
// // // // //     {
// // // // //         context.HttpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"X-Basic-Authorization\"";
// // // // //         context.Result = new UnauthorizedResult();
// // // // //     }

// // // // //     private bool IsValidCredentials(string username, string password)
// // // // //     {
// // // // //         return username == _username && password == _password;
// // // // //     }
// // // // // }




// // // // using System.Text;
// // // // using Microsoft.AspNetCore.Http;

// // // // public class BasicAuthMiddleware
// // // // {
// // // //     private readonly RequestDelegate _next;
// // // //     private readonly string _username;
// // // //     private readonly string _password;

// // // //     public BasicAuthMiddleware(RequestDelegate next, string username, string password)
// // // //     {
// // // //         _next = next;
// // // //         _username = username;
// // // //         _password = password;
// // // //     }

// // // //     public async Task InvokeAsync(HttpContext context)
// // // //     {
// // // //         // Check if the request is for Swagger resources
// // // //         if (context.Request.Path.StartsWithSegments("/swagger"))
// // // //         {
// // // //             string authHeader = context.Request.Headers["Authorization"];

// // // //             if (authHeader != null && authHeader.StartsWith("Basic "))
// // // //             {
// // // //                 // Extract credentials
// // // //                 var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
// // // //                 var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
// // // //                 var credentials = decodedCredentials.Split(':', 2);

// // // //                 if (credentials.Length == 2 && 
// // // //                     credentials[0] == _username && 
// // // //                     credentials[1] == _password)
// // // //                 {
// // // //                     // Credentials valid, continue to next middleware
// // // //                     await _next.Invoke(context);
// // // //                     return;
// // // //                 }
// // // //             }

// // // //             // If we got here, authentication failed - send challenge
// // // //             context.Response.StatusCode = 401; // Unauthorized
// // // //             context.Response.Headers.Add("WWW-Authenticate", "Basic realm=\"Swagger UI\"");
// // // //             return;
// // // //         }

// // // //         // Not a Swagger request, continue
// // // //         await _next.Invoke(context);
// // // //     }
// // // // }

// // using System;
// // using System.Net;
// // using System.Text;
// // using System.Threading.Tasks;
// // using Microsoft.AspNetCore.Http;

// // public class SwaggerBasicAuthMiddleware
// // {
// //     private readonly RequestDelegate _next;
// //     private readonly string _username;
// //     private readonly string _password;

// //     public SwaggerBasicAuthMiddleware(RequestDelegate next, string username, string password)
// //     {
// //         _next = next;
// //         _username = username;
// //         _password = password;
// //     }

// //     public async Task InvokeAsync(HttpContext context)
// //     {
// //         Console.WriteLine($"Request path: {context.Request.Path}");
// //         if (IsSwaggerRequest(context.Request))
// //         {
// //             Console.WriteLine("Swagger request detected");
// //             // Rest of the code...
// //         }
// //         // Check if the request is for Swagger endpoints or UI resources
// //         if (IsSwaggerRequest(context.Request))
// //         {
// //             if (!IsAuthorized(context))
// //             {
// //                 // Return authentication challenge
// //                 context.Response.Headers["WWW-Authenticate"] = "Basic";
// //                 context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
// //                 return;
// //             }
// //         }

// //         await _next.Invoke(context);
// //     }

// //     private bool IsSwaggerRequest(HttpRequest request)
// //     {
// //         return request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
// //                request.Path.StartsWithSegments("/api-docs", StringComparison.OrdinalIgnoreCase);
// //     }

// //     private bool IsAuthorized(HttpContext context)
// //     {
// //         // Get the Authorization header
// //         string authHeader = context.Request.Headers["Authorization"];
// //         if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic "))
// //             return false;

// //         try
// //         {
// //             // Extract and decode the credentials
// //             string encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
// //             string decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
// //             string[] credentials = decodedCredentials.Split(':', 2);

// //             string username = credentials[0];
// //             string password = credentials[1];

// //             // Validate credentials
// //             return username == _username && password == _password;
// //         }
// //         catch
// //         {
// //             return false;
// //         }
// //     }
// // }

// // using Microsoft.AspNetCore.Http;

// // public class SwaggerAuthMiddleware
// // {
// //     private readonly RequestDelegate _next;
// //     private readonly string _username;
// //     private readonly string _password;

// //     public SwaggerAuthMiddleware(RequestDelegate next, string username, string password)
// //     {
// //         _next = next;
// //         _username = username;
// //         _password = password;
// //     }

// //     public async Task InvokeAsync(HttpContext context)
// //     {
// //         // Check if this is a Swagger request
// //         if (context.Request.Path.StartsWithSegments("/swagger") && 
// //             !context.Request.Path.Value.Contains("swagger-login"))
// //         {
// //             // Check if user is authenticated via session
// //             bool isAuthenticated = context.Session.GetString("SwaggerAuthenticated") == "true";

// //             if (!isAuthenticated)
// //             {
// //                 // Redirect to login page
// //                 context.Response.Redirect("/swagger-login.html");
// //                 return;
// //             }
// //         }
// //         else if (context.Request.Path == "/swagger-auth" && context.Request.Method == "POST")
// //         {
// //             // Handle login form submission
// //             var form = await context.Request.ReadFormAsync();
// //             var username = form["username"];
// //             var password = form["password"];

// //             if (username == _username && password == _password)
// //             {
// //                 // Set authentication in session
// //                 context.Session.SetString("SwaggerAuthenticated", "true");

// //                 // Redirect to Swagger UI
// //                 context.Response.Redirect("/swagger");
// //                 return;
// //             }
// //             else
// //             {
// //                 // Redirect back to login with error
// //                 context.Response.Redirect("/swagger-login.html?error=true");
// //                 return;
// //             }
// //         }

// //         await _next(context);
// //     }
// // }

// // using Microsoft.AspNetCore.Http;

// // public class SwaggerBasicAuthMiddleware
// //     {
// //         private readonly RequestDelegate _next;
// //         public SwaggerBasicAuthMiddleware(RequestDelegate next)
// //         {
// //             _next = next;
// //         }

// //         public async Task InvokeAsync(HttpContext context)
// //         {
// //             if (context.Request.Path.StartsWithSegments("/swagger"))
// //             {
// //                 if (context.Session.GetString("SwaggerAuthenticated") == "true" || context.Request.Path.StartsWithSegments("/swagger/login"))
// //                 {
// //                     await _next.Invoke(context).ConfigureAwait(false);
// //                     return;
// //                 }
// //                 else
// //                 {
// //                     context.Response.Redirect("/swagger/login");
// //                     return;
// //                 }
// //             }
// //             else
// //             {
// //                 await _next.Invoke(context).ConfigureAwait(false);
// //             }
// //         }
// //     }


// using Microsoft.AspNetCore.Http;

// public class SwaggerAuthMiddleware
// {
//     private readonly RequestDelegate _next;
//     private readonly string _username;
//     private readonly string _password;

//     public SwaggerAuthMiddleware(RequestDelegate next, string username, string password)
//     {
//         _next = next;
//         _username = username;
//         _password = password;
//     }

//     public async Task InvokeAsync(HttpContext context)
//     {
//         // Check if this is a Swagger request
//         if (context.Request.Path.StartsWithSegments("/swagger") && 
//             !context.Request.Path.Value.Contains("swaggerlogin"))
//         {
//             // Check if user is authenticated via session
//             bool isAuthenticated = context.Session.GetString("SwaggerAuthenticated") == "true";

//             if (!isAuthenticated)
//             {
//                 // Redirect to login page
//                 context.Response.Redirect("/swaggerlogin.html");
//                 return;
//             }
//         }
//         else if (context.Request.Path == "/swagger-auth" && context.Request.Method == "POST")
//         {
//             // Handle login form submission
//             var form = await context.Request.ReadFormAsync();
//             var username = form["username"];
//             var password = form["password"];

//             if (username == _username && password == _password)
//             {
//                 // Set authentication in session
//                 context.Session.SetString("SwaggerAuthenticated", "true");
                
//                 // Redirect to Swagger UI
//                 context.Response.Redirect("/swagger");
//                 return;
//             }
//             else
//             {
//                 // Redirect back to login with error
//                 context.Response.Redirect("/swaggerlogin.html?error=true");
//                 return;
//             }
//         }

//         await _next(context);
//     }
// }