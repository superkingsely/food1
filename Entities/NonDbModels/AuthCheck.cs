
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Filters;
// using System;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;

// namespace Entities.NonDbModels
// {
//     [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
//     public class CustomAuthorizer : Attribute, IAllowAnonymous, IAuthorizationFilter
//     {
//         private readonly string Claim;
//         private readonly AuthorizationCheckType CheckType;
//         public CustomAuthorizer(string claim, AuthorizationCheckType authorizationCheckType)
//         {
//             Claim = claim;
//             CheckType = authorizationCheckType;
//         }

//         public void OnAuthorization(AuthorizationFilterContext context)
//         {
//             switch (CheckType)
//             {
//                 case AuthorizationCheckType.AuthorizeByRole:
//                     {
//                         var result = AuthorizeByRoleClaims(context);
//                         if (result != null)
//                             return;
//                         break;
//                     }

//                 case AuthorizationCheckType.AuthorizeByUser:
//                     {
//                         var contextResult = AuthorizeByUserClaims(context);
//                         if (contextResult != null)
//                             return;
//                         break;
//                     }

//                 // case AuthorizationCheckType.AuthorizeByCircuit:
//                 //     {
//                 //         var contextResult = AuthorizeByCircuitClaims(context);
//                 //         if (contextResult != null)
//                 //             return;
//                 //         break;
//                 //     }
//             }

//             return;
//         }

//         private AuthorizationFilterContext AuthorizeByRoleClaims(AuthorizationFilterContext context)
//         {
//             var dbContext = context.HttpContext
//                   .RequestServices
//                   .GetService(typeof(RepositoryContext)) as RepositoryContext;

//             var UserRoleName = context.HttpContext.User.FindFirstValue(ClaimTypes.Role);
//             var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            

//             var role = dbContext.Roles.FirstOrDefault(c => c.Name == UserRoleName);
//             if (role == null)
//             {
//                 context.Result = new UnauthorizedResult();
//                 return context;
//             }

//             var roleContainsClaim = dbContext.RoleClaims.FirstOrDefault(c => c.RoleId == role.Id && c.ClaimValue == Claim);
//             if (roleContainsClaim == null)
//             {
//                 context.Result = new UnauthorizedResult();
//                 return context;
//             }

//             return null;
//         }

//         private AuthorizationFilterContext AuthorizeByUserClaims(AuthorizationFilterContext context)
//         {
//             var dbContext = context.HttpContext
//                   .RequestServices
//                   .GetService(typeof(RepositoryContext)) as RepositoryContext;

//             var UserRoleName = context.HttpContext.User.FindFirstValue(ClaimTypes.Role);
//             var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

//             if (userId == null)
//             {
//                 context.Result = new UnauthorizedResult();
//                 return context;
//             }

//             var userHasClaim = dbContext.UserClaims.FirstOrDefault(c => c.UserId == userId && c.ClaimValue == Claim);
//             if (userHasClaim == null)
//             {
//                 context.Result = new UnauthorizedResult();
//                 return context;
//             }

//             return null;
//         }

//     }


//     public enum AuthorizationCheckType
//     {
//         AuthorizeByRole,
//         AuthorizeByUser,
//         AuthorizeByCircuit
//     }
// }
