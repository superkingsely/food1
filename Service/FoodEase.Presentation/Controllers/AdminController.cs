using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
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
    public class AdminController : ControllerBase
    {
        private readonly IServiceManager _service;

        public AdminController(IServiceManager service)
        {
            _service = service;
        }

        //DUMMY PUSH 
        [AllowAnonymous]
        [HttpPost("create-Admin")]
        public async Task<IActionResult> AddAdmin(CreateAdminDto model)
        {

            var addResult = await _service.UserService.CreateAdmin(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        // [AllowAnonymous]
        // [HttpGet("list-all")]
        // public async Task<IActionResult> GetAdmins()
        // {
        //     var admin = await _service.AdminService.GetAllAdmins();

        //     return Ok(ResponseBuilder.BuildResponse(null, admin.Data));
        // }

        //[AllowAnonymous]
        [HttpGet("get-admin-by-id")]
        public async Task<IActionResult> GetAdminById(string adminId)
        {
            var getResult = await _service.AdminService.GetAdmin(adminId, false);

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


        [HttpPut("update-Admin")]
        public async Task<IActionResult> UpdateAdmin(string adminId, UpdateAdminDto model)
        {
            var result = await _service.AdminService.UpdateAdmin(adminId, model);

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
        public async Task<IActionResult> ToggleAdmin(string adminId)
        {
            var updateResult = await _service.AdminService.ToggleAdmin(adminId);

            if (updateResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", updateResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data));
            }
        }
    }
}

