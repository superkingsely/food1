using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    //[Authorize]
    public class SwaggerLoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SwaggerLoginOptions _authOptions;
        private readonly ILogger<SwaggerLoginController> _logger;

        public SwaggerLoginController(IOptions<SwaggerLoginOptions> authOptions, ILogger<SwaggerLoginController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
            _authOptions = authOptions.Value;
            _logger = logger;
        }

        // [HttpPost("logout")]
        // public IActionResult Logout()
        // {
        //     _logger.LogInformation("Logout requested");

        //     // Clear any auth cookies
        //     Response.Cookies.Delete("SwaggerAuth");

        //     // If using sessions, clear those too
        //     HttpContext.Session.Clear();

        //     return Ok(new { success = true, message = "Logged out successfully" });
        // }

        // [HttpGet("status")]
        // public IActionResult GetAuthStatus()
        // {
        //     // Check both cookie and session
        //     var authCookie = Request.Cookies["SwaggerAuth"];
        //     var sessionAuth = HttpContext.Session.GetString("SwaggerAuthenticated");

        //     bool isAuthenticated = (!string.IsNullOrEmpty(authCookie) && authCookie == "authenticated") ||
        //                         (!string.IsNullOrEmpty(sessionAuth) && sessionAuth == "true");

        //     _logger.LogInformation("Auth status check - Cookie: {Cookie}, Session: {Session}, Result: {Result}", 
        //                         authCookie, sessionAuth, isAuthenticated);

        //     return Ok(new { authenticated = isAuthenticated });
        // }

        // [HttpPost("validate")]
        // public IActionResult SwaggerLogin([FromBody] LoginRequest request)
        // {
        //     _logger.LogInformation("Login attempt received for username: {Username}", request?.Username);
  
        //     if (string.IsNullOrEmpty(_authOptions.Username))
        //     {
        //         _logger.LogError("SwaggerAuth configuration not found or Username is empty");
        //         return BadRequest(new { success = false, error = "Server configuration error" });
        //     }

        //     if (request == null)
        //     {
        //         _logger.LogWarning("Login request is null");
        //         return BadRequest(new { success = false, error = "Invalid request" });
        //     }

        //     bool isValid = request.Username == _authOptions.Username && 
        //                   request.Password == _authOptions.Password;

        //     _logger.LogInformation("Login validation result: {IsValid} for user: {Username}", 
        //                          isValid, request.Username);

        //     if (isValid)
        //     {
        //         // Set session/cookie for Swagger access
        //         HttpContext.Session.SetString("SwaggerAuthenticated", "true");

        //         return Ok(new { success = true });
        //     }

        //     return Ok(new { success = false });


        // }

        // [HttpGet("test")]
        // public IActionResult Test()
        // {
        //     _logger.LogInformation("Test endpoint called");
        //     return Ok(new { 
        //         message = "SwaggerAuth controller is working",
        //         configuredUsername = !string.IsNullOrEmpty(_authOptions.Username) ? "Yes" : "No",
        //         timestamp = DateTime.UtcNow
        //     });
        // }

        [HttpPost("/swagger/login")]
        public async Task<IActionResult> SwaggerLogin([FromForm] string username, [FromForm] string password)
        {
            // If FromForm binding fails, read manually
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                var form = await Request.ReadFormAsync();
                username = form["username"];
                password = form["password"];
            }
            if (username == _authOptions.Username
                && password == _authOptions.Password)
            {

                HttpContext.Session.SetString("SwaggerAuthenticated", "true");
                return Redirect("/swagger");
            }
            else
            {
                return BadRequest("Invalid credentials");
            }
        }

        [HttpGet("/swagger/login")]
        public IActionResult LoginPage()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "swagger-login.html");
            
            if (System.IO.File.Exists(filePath)) return PhysicalFile(filePath, "text/html");

            return NotFound("Login page not found.");

        }
        

        
    }
}

