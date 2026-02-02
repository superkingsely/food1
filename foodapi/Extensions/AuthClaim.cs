// using Microsoft.AspNetCore.Authorization;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Options;
// using Contracts;
// using System.Security.Claims;

// namespace Auth
// {
//     public class HasPermissionAttribute : AuthorizeAttribute
//     {
//         public HasPermissionAttribute(string permission) : base(permission)
//         {

//         }
//     }

//     public class PermissionRequirement : IAuthorizationRequirement
//     {
//         public string Permission { get; init; }

//         public PermissionRequirement(string permission)
//         {
//             Permission = permission;
//         }
//     }

//     public class PermissionAuthorizationPolicyProvider :
//         DefaultAuthorizationPolicyProvider
//     {
//         public PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
//             : base(options)
//         {
//         }

//         public async override Task<AuthorizationPolicy> GetPolicyAsync(string policyName)
//         {
//             var policy = await base.GetPolicyAsync(policyName);

//             if (policy is not null)
//             {
//                 return policy;
//             }
//             else
//             {
//                 return new AuthorizationPolicyBuilder()
//                     .AddRequirements(new PermissionRequirement(policyName))
//                     .Build();
//             }
//         }
//     }

//     public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
//     {
//         private readonly IServiceScopeFactory serviceScopeFactory;

//         public PermissionAuthorizationHandler(IServiceScopeFactory serviceScopeFactory)
//         {
//             this.serviceScopeFactory = serviceScopeFactory;
//         }

//         protected async override Task HandleRequirementAsync(
//             AuthorizationHandlerContext context,
//             PermissionRequirement requirement)
//         {
//             var userId = context.User.FindFirst(ClaimTypes.NameIdentifier).Value;

//             if (userId == null)
//             {
//                 return;
//             }

//             var userRole = context.User.FindFirst(ClaimTypes.Role).Value;
//             if (userRole == null)
//             {
//                 return;
//             }

//             using IServiceScope serviceScope = serviceScopeFactory.CreateScope();

//             var repoManager = serviceScope.ServiceProvider
//                 .GetRequiredService<IRepositoryManager>();

//             var claimExists = await repoManager.RoleClaim.VerifyRoleClaim(userRole, requirement.Permission, false);

//             if (claimExists)
//             {
//                 context.Succeed(requirement);
//             }
//             else
//             {
//                 return;
//             }
//         }
//     }
// }