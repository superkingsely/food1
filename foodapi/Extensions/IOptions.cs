using System;
using Entities.NonDbModels;

namespace FoodEase.Extensions
{
	   public static class IOptions
    {
        public static IServiceCollection ConfigureAppSetting(this IServiceCollection services, IConfiguration configuration)
        {
            return services.Configure<JWT>(configuration.GetSection("JWT"));
        }
    }
}

