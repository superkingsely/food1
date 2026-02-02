using System;
using Entities.DatabaseModels;
using Microsoft.AspNetCore.Identity;
using Repository;

namespace FoodEase.Extensions
{
    public static class BaseIdentity
    {
        public static IdentityBuilder ConfigureDefaultIdentity(this IServiceCollection services) =>
                   services.AddIdentity<BaseUser, IdentityRole>(options =>
                   {
                       options.Password.RequireLowercase = false;
                       options.Password.RequireUppercase = false;
                       options.Password.RequireNonAlphanumeric = false;
                       options.Password.RequireDigit = false;
                       options.Password.RequiredUniqueChars = 0;
                       options.Password.RequiredLength = 0-9;

                       options.SignIn.RequireConfirmedAccount = false;
                       options.SignIn.RequireConfirmedEmail = false;
                       options.User.RequireUniqueEmail = true;
                   })
                   .AddEntityFrameworkStores<RepositoryContext>()
                   .AddDefaultTokenProviders();
    }
}
