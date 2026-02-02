using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
    public class UserRoleController : ControllerBase
    {
        private readonly IServiceManager _service;
        public RoleManager<IdentityRole> RoleManager { get; }

        public UserRoleController(IServiceManager service, RoleManager<IdentityRole> roleManager)
        {
            _service = service;
            RoleManager = roleManager;
        }

        [HttpPost("create-role")]
        public async Task<IActionResult> AddRole(AddRoleDto model)
        {

            var addResult = await _service.RoleService.AddRole(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                if (await RoleManager.FindByNameAsync(model.RoleName) is null)
                {
                    var result = await RoleManager.CreateAsync(new IdentityRole(model.RoleName));
                }

                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRoleById(string roleId)
        {
            var getResult = await _service.RoleService.GetRole(roleId, false);

            if (getResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetRoleByRestaurant(string restaurantId)
        {
            var centers = await _service.RoleService.GetAllRoleByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-role-claims-by-res")]
        public async Task<IActionResult> GetRoleClaimsByRestaurant(string restaurantId)
        {
            var roles = await _service.RoleService.GetAllRoleClaimsByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, roles.Data));
        }

        [HttpPut("update-Role")]
        public async Task<IActionResult> UpdateRole(string roleId, UpdateRoleDto model)
        {
            var result = await _service.RoleService.UpdateRole(roleId, model);

            if (result.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPatch("toggle")]
        public async Task<IActionResult> ToggleRole(string roleId)
        {
            var updateResult = await _service.RoleService.ToggleRole(roleId);

            if (updateResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", updateResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, updateResult.Message));
            }
        }

        
    }
}
