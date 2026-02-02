using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace FoodEase.Extensions
{
	public static class SwaggerBaseConfig
	{
        public static IServiceCollection ConfigureSwagger(this IServiceCollection services)
        {
            return services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = @"JWT Authorization header using the Bearer scheme. Example: 'Bearer eyJhbGci5'",
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });

            });
        }
    }

    public class SwaggerLoginMiddleware
    {
        private readonly RequestDelegate _next;
        public SwaggerLoginMiddleware(RequestDelegate next)
        {
            _next = next;
        }
    
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                if (context.Session.GetString("SwaggerAuthenticated") == "true" || context.Request.Path.StartsWithSegments("/swagger/login"))
                {
                    await _next.Invoke(context).ConfigureAwait(false);
                    return;
                }
                else
                {
                    context.Response.Redirect("/swagger/login");
                    return;
                }
            }
            else
            {
                await _next.Invoke(context).ConfigureAwait(false);
            }
        }
    }
    public static class APIVersioning
    {
        public static IServiceCollection AddApiVersioningExtension(this IServiceCollection services)
        {
            return services.AddApiVersioning(setup =>
            {
                setup.DefaultApiVersion = new ApiVersion(1, 0);
                setup.AssumeDefaultVersionWhenUnspecified = true;
                setup.ReportApiVersions = true;
            });
        }

        public static IServiceCollection AddApiVersionedExplorerExtension(this IServiceCollection services)
        {
            return services.AddVersionedApiExplorer(setup =>
            {
                setup.GroupNameFormat = "'v'VVV";
                setup.SubstituteApiVersionInUrl = true;
            });
        }
    }
}


