using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

// public class LoggingMiddleware
// {
//     private readonly RequestDelegate _next;
//     private readonly ILogger<LoggingMiddleware> _logger;

//     public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
//     {
//         _next = next;
//         _logger = logger;
//     }

//     public async Task InvokeAsync(HttpContext context)
//     {
//         try
//         {
//             var startTime = DateTime.UtcNow;
            
//             // Log the request
//             _logger.LogInformation(
//                 "Request: {Method} {Path} started at {StartTime}",
//                 context.Request.Method,
//                 context.Request.Path,
//                 startTime);

//             await _next(context);

//             // Log the response
//             var duration = DateTime.UtcNow - startTime;
//             _logger.LogInformation(
//                 "Response: {Method} {Path} completed with status {StatusCode} in {Duration}ms",
//                 context.Request.Method,
//                 context.Request.Path,
//                 context.Response.StatusCode,
//                 duration.TotalMilliseconds);
//         }
//         catch (Exception ex)
//         {
//             _logger.LogError(ex, 
//                 "Request {Method} {Path} failed",
//                 context.Request.Method,
//                 context.Request.Path);
//             throw;
//         }
//     }
// }

// public class LoggingMiddleware
// {
//     private readonly RequestDelegate _next;
//     private readonly ILogger<LoggingMiddleware> _logger;

//     public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
//     {
//         _next = next;
//         _logger = logger;
//     }

//     public async Task InvokeAsync(HttpContext context)
//     {
//         try
//         {
//             var startTime = DateTime.UtcNow;

//             // Enable buffering for the request body so it can be read multiple times
//             context.Request.EnableBuffering();

//             // Read the request body
//             string requestBody = await GetRequestBody(context.Request);

//             // Get request headers
//             var headers = context.Request.Headers
//                 .ToDictionary(h => h.Key, h => h.Value.ToString());

//             // Get query parameters
//             var queryParams = context.Request.QueryString.ToString();

//             // Log the complete request
//             _logger.LogInformation(
//                 "Request Details: {@RequestInfo}",
//                 new
//                 {
//                     Timestamp = startTime,
//                     Method = context.Request.Method,
//                     Path = context.Request.Path,
//                     QueryString = queryParams,
//                     Headers = headers,
//                     Body = requestBody,
//                     IPAddress = context.Connection.RemoteIpAddress?.ToString(),
//                     UserAgent = context.Request.Headers.UserAgent.ToString()
//                 });

//             // Create a response body wrapper to capture the response
//             var originalBody = context.Response.Body;
//             using var responseBody = new MemoryStream();
//             context.Response.Body = responseBody;

//             await _next(context);

//             // Capture response details
//             var duration = DateTime.UtcNow - startTime;
//             string responseContent = await GetResponseBody(responseBody);
//             context.Response.Body = originalBody;
//             await responseBody.CopyToAsync(originalBody);

//             // Log the complete response
//             _logger.LogInformation(
//                 "Response Details: {@ResponseInfo}",
//                 new
//                 {
//                     Duration = duration.TotalMilliseconds,
//                     StatusCode = context.Response.StatusCode,
//                     Headers = context.Response.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
//                     Body = responseContent
//                 });
//         }
//         catch (Exception ex)
//         {
//             _logger.LogError(ex,
//                 "Request failed: {@ErrorInfo}",
//                 new
//                 {
//                     Method = context.Request.Method,
//                     Path = context.Request.Path,
//                     ErrorMessage = ex.Message,
//                     StackTrace = ex.StackTrace
//                 });
//             throw;
//         }
//     }

//     private async Task<string> GetRequestBody(HttpRequest request)
//     {
//         try
//         {
//             using var reader = new StreamReader(
//                 request.Body,
//                 encoding: Encoding.UTF8,
//                 detectEncodingFromByteOrderMarks: false,
//                 leaveOpen: true);
//             var body = await reader.ReadToEndAsync();
//             request.Body.Position = 0;
//             return body;
//         }
//         catch
//         {
//             return string.Empty;
//         }
//     }

//     private async Task<string> GetResponseBody(MemoryStream responseBody)
//     {
//         try
//         {
//             responseBody.Position = 0;
//             using var reader = new StreamReader(responseBody);
//             var body = await reader.ReadToEndAsync();
//             responseBody.Position = 0;
//             return body;
//         }
//         catch
//         {
//             return string.Empty;
//         }
//     }
// }

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;


    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger,IHttpContextAccessor httpContextAccessor)
    {
        _next = next;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;

        // Create a copy of the request body
        var originalRequestBody = context.Request.Body;

        string userId = "Anonymous";
        try
        {
            userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) 
                    ?? _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault() 
                    ?? "Anonymous";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error extracting user ID");
        }
        
        try
        {
            var requestBodyContent = await ReadRequestBodyAsync(context.Request);

            // Create a copy of the response body
            var originalResponseBody = context.Response.Body;
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;
            
            userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) 
                    ?? _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault() 
                    ?? "Anonymous";

            try
            {
                await _next(context);

                memoryStream.Position = 0;
                var responseBodyContent = await new StreamReader(memoryStream).ReadToEndAsync();
                memoryStream.Position = 0;

                // Log both request and response
                _logger.LogInformation(
                "HTTP {RequestMethod} {RequestPath} by User {UserId} responded {StatusCode} in {Elapsed:0.0000}ms " +
                "Request Body: {RequestBody} " +
                "Response Body: {ResponseBody}",
                context.Request.Method,
                context.Request.Path,
                userId,
                context.Response.StatusCode,
                (DateTime.UtcNow - startTime).TotalMilliseconds,
                requestBodyContent,
                responseBodyContent);

                // Copy the response to the original stream
                await memoryStream.CopyToAsync(originalResponseBody);
            }
            finally
            {
                context.Response.Body = originalResponseBody;
            }
        }
        finally
        {
            context.Request.Body = originalRequestBody;
        }
    }

    private async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        request.EnableBuffering();

        using var reader = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true);

        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;

        return body;
    }
}