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
    public class RestaurantSettingController : ControllerBase
    {
        private readonly IServiceManager _service;

        public RestaurantSettingController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all")]
        public async Task<IActionResult> GetRestaurantSettinges(string restaurantId)
        {
            var RestaurantSetting = await _service.RestaurantSettingService.GetAllRestaurantSetting(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, RestaurantSetting.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRestaurantSettingById(string restaurantSettingId)
        {
            var getResult = await _service.RestaurantSettingService.GetRestaurantSetting(restaurantSettingId, false);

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

        [HttpPost("create-Restaurant-setting")]
        public async Task<IActionResult> AddRestaurantSetting(AddRestaurantSettingDto model)
        {

            var addResult = await _service.RestaurantSettingService.AddRestaurantSetting(model, true);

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

        [HttpPut("update-Restaurant-setting")]
        public async Task<IActionResult> UpdateRestaurantSetting(string restaurantSettingId, UpdateRestaurantSettingDto model)
        {
            var result = await _service.RestaurantSettingService.UpdateRestaurantSetting(restaurantSettingId, model);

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
        public async Task<IActionResult> ToggleRestaurantSetting(string RestaurantSettingId)
        {
            var updateResult = await _service.RestaurantSettingService.ToggleRestaurantSetting(RestaurantSettingId);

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
