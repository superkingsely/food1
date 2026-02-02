using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [Authorize]
    public class ClaimController : ControllerBase
    {
        private readonly IServiceManager _service;
        private readonly RoleManager<IdentityRole> RoleManager;

        public ClaimController(IServiceManager service, RoleManager<IdentityRole> roleManager)
        {
            _service = service;
            RoleManager = roleManager;
        }

        [HttpPost("add-claim")]
        [ProducesResponseType(typeof(GlobalResponse<GetClaimDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddClaim(AddClaimDto model)
        {
            var addClaimResult = await _service.ClaimService.AddClaimAsync(model);

            if(addClaimResult.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("failed", addClaimResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, addClaimResult.Data));
            }
        }


        [HttpPost("add-claims-to-role")]
        [ProducesResponseType(typeof(GlobalResponse<GetRoleWithClaimsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddClaimsToRole(RemoveOrAssignClaimsToRoleDto model)
        {
            var result = await _service.ClaimService.AddClaimsToRoleAsync(model);

            if(result.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
        }

        [HttpGet("user-role-with-claim")]
        [ProducesResponseType(typeof(GlobalResponse<GetRoleWithClaimsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UserRoleWithClaim(string idNumber, string pin)
        {
            var getRoleResult = await _service.ClaimService.UserRoleWithClaims(idNumber, pin);

            if (getRoleResult.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("Failed", getRoleResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else if(getRoleResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Not Found", getRoleResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getRoleResult.Data));
            }
        }

        [HttpGet("get-role-with-claim")]
        [ProducesResponseType(typeof(GlobalResponse<GetRoleWithClaimsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRole(string roleId, string restaurantId)
        {
            var getRoleResult = await _service.ClaimService.GetRoleWithClaims(roleId, restaurantId);


            if (getRoleResult.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("Failed", getRoleResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else if(getRoleResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Not Found", getRoleResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getRoleResult.Data));
            }
        }

        [HttpGet("pos-get-role-with-claim")]
        [ProducesResponseType(typeof(GlobalResponse<GetRoleWithClaimsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRoleWithClaim(string roleName, string restaurantId)
        {
            var getRoleResult = await _service.ClaimService.POSGetRoleWithClaims(roleName, restaurantId);

            if (getRoleResult.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("Failed", getRoleResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else if(getRoleResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Not Found", getRoleResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getRoleResult.Data));
            }
        }


        [HttpGet("ViewAll")]
        public async Task<IActionResult> ViewAllClaims()
        {
            return Ok(ResponseBuilder.BuildResponse(null, ClaimStore.DefaultClaims.Select(c => c.Value)));
        }

        [HttpGet("ViewByRole")]
        public async Task<IActionResult> ViewByRole(string rolename)
        {
            if (string.IsNullOrWhiteSpace(rolename))
            {
                ModelState.AddModelError("BadRequest", "RoleId cannot be null or whitespace");
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var role = await RoleManager.Roles.SingleOrDefaultAsync(c => c.Name == rolename);

            if (role == null)
            {
                ModelState.AddModelError("BadRequest", "Role not found");
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var result = await RoleManager.GetClaimsAsync(role);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("ViewByUser")]
        public async ValueTask<IActionResult> ViewClaimsByUser(string userId)
        {
           var claims = await _service.ClaimService.GetClaimByUser(userId, false);

           return Ok(ResponseBuilder.BuildResponse(null, claims.Data));
           
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetClaims()
        {
            var admin = await _service.ClaimService.GetAllCliams(false);

            return Ok(ResponseBuilder.BuildResponse(null, admin.Data));
        }

        [HttpPost("AddClaimsToUser")]
        //[Authorize(Roles = "Admin,Manager,Supervisor")]
    
        public async Task<IActionResult> AddClaimsToUser(ClaimRequestForUser request)
        {
            var addResult = await _service.ClaimService.AddClaimsToUser(request);

            if (addResult.Status == ResponseStatus.Success)
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));


            ModelState.AddModelError("BadRequest", addResult.Message);
            return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
        }


        [HttpPost("UpdateUserClaims")]
        //[Authorize(Roles = "Admin,Manager,Supervisor")]
        public async Task<IActionResult> UpdateUserClaims(ClaimRequestForUser request)
        {
            var addResult = await _service.ClaimService.UpdateUserClaims(request);

            if (addResult.Status == ResponseStatus.Success)
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));


            ModelState.AddModelError("BadRequest", addResult.Message);
            return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
        }


        [HttpPost("RemoveClaimsFromUser")]
        //[Authorize(Roles = "Admin,Manager,Supervisor")]
        public async Task<IActionResult> RemoveClaimsFromUser(ClaimRequestForUser request)
        {
            var addResult = await _service.ClaimService.RemoveClaimsFromUser(request);


            if (addResult.Status == ResponseStatus.Success)
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));

            ModelState.AddModelError("BadRequest", addResult.Message);
            return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
        }

        [HttpPost("remove-claims-from-role")]
        [ProducesResponseType(typeof(GlobalResponse<GetRoleWithClaimsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveClaimsFromRole(RemoveOrAssignClaimsToRoleDto model)
        {
            var result = await _service.ClaimService.RemoveClaimsFromRole(model);

            if (result.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
        }


   









    }
}
