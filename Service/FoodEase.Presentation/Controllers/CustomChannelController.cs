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
    [Authorize]
    public class CustomChannelController : ControllerBase
    {
        private readonly IServiceManager _service;

        public CustomChannelController(IServiceManager service)
        {
            _service = service;
        }

        //[AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetCustomChannels()
        {
            var customChannel = await _service.CustomChannelService.GetAllCustomChannel();

            return Ok(ResponseBuilder.BuildResponse(null, customChannel.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetCustomChannelsByRestaurant(string  restaurantId)
        {
            var customChannel = await _service.CustomChannelService.GetAllChannelsByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, customChannel.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-revenuecenter")]
        public async Task<IActionResult> GetCustomChannelByRevenueCenter(string restaurantId, string revenueCenterId)
        {
            var customChannel = await _service.CustomChannelService.GetAllChannelsByRevenueCenter(restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, customChannel.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetCustomChannelById(string customChannelId)
        {
            var getResult = await _service.CustomChannelService.GetCustomChannel(customChannelId, false);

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

        
        [HttpPost("create-custom-channel")]
        public async Task<IActionResult> AddCustomChannel(AddCustomChannelDto model)
        {

            var addResult = await _service.CustomChannelService.AddCustomChannel(model, true);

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

        [HttpPut("update-channel")]
        public async Task<IActionResult> UpdateCustomChannel(string customChannelId, UpdateCustomChannelDto model)
        {
            var result = await _service.CustomChannelService.UpdateCustomChannel(customChannelId, model);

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
        public async Task<IActionResult> ToggleCustomChannel(string customChannelId)
        {
            var updateResult = await _service.CustomChannelService.ToggleCustomChannel(customChannelId);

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
