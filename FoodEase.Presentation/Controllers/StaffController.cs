using Entities.DataTransferObjects;
using Entities.NonDbModels;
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
    public class StaffController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StaffController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all")]
        //[Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetStaffs()
        {
            var staffs = await _service.StaffService.GetAllStaff();

            return Ok(ResponseBuilder.BuildResponse(null, staffs.Data));
        }

        [AllowAnonymous]
       [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStaffByRestaurant(string restaurantId)
        {
            var centers = await _service.StaffService.GetAllStaffByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [HttpGet("fetch-drivers")]
        public async Task<IActionResult> FetchDrivers(string restaurantId, string revenueCenterId)
        {
            var drivers = await _service.StaffService.FetchDrivers(restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, drivers.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStaffById(string staffId)
        {
            var getResult = await _service.StaffService.GetStaff(staffId, false);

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
        [HttpPost("create-staff")]
        public async Task<IActionResult> AddStaff(AddStaffDto model)
        {

            var addResult = await _service.UserService.CreateStaff(model, true);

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

        [HttpPost("bulk-upload")]
        public async Task<IActionResult> BulkUpload([FromQuery] BulkUploadStaffDto model)
        {

            var addResult = await _service.UserService.BulkUploadStaff(model, true);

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

        //[AllowAnonymous]
        [HttpPost("create-multi-staff")]
        public async Task<IActionResult> AddMultiStaff(List<AddStaffDto> model, string restaurantId)
        {

            var addResult = await _service.UserService.CreateMultiStaff(model, restaurantId, true);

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

        [AllowAnonymous]
        [HttpPut("update-staff")]
        public async Task<IActionResult> UpdateStaff(string staffId, UpdateStaffDto model)
        {
            var result = await _service.StaffService.UpdateStaff(staffId, model);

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
        public async Task<IActionResult> Togglestaff(string staffId)
        {
            var updateResult = await _service.StaffService.ToggleStaff(staffId);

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


        [HttpDelete("remove-staff")]
        public async Task<IActionResult> RemoveStaff(string staffId)
        {
            var deleteResult = await _service.StaffService.RemoveStaff(staffId);

            if (deleteResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", deleteResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, deleteResult.Data));
            }
        }
    }
}
