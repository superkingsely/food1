using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class RevenueCenterController : ControllerBase
    {
        private readonly IServiceManager _service;

        public RevenueCenterController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetRevenueCenters()
        {
            var revenueCenters = await _service.RevenueCenterService.GetAllRevenueCenters();

            return Ok(ResponseBuilder.BuildResponse(null, revenueCenters.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRevenueCenterById(string revenueCenterId)
        {
            var getResult = await _service.RevenueCenterService.GetRevenueCenter(revenueCenterId, false);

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
        public async Task<IActionResult> GetRevenueCenterByRestaurant(string restaurantId)
        {
            var centers = await _service.RevenueCenterService.GetAllRevenueCentersByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-office-rev-centers")]
        public async Task<IActionResult> GetOfficeRevenueCenter(string restaurantId)
        {
            var centers = await _service.RevenueCenterService.GetOfficeRevCenters(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [AllowAnonymous]
        [HttpPost("create-revenueCenter")]
        public async Task<IActionResult> AddRevenueCenter(AddRevenueCenterDto model)
        {

            var addResult = await _service.RevenueCenterService.AddRevenueCenter(model, true);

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

        [HttpPost("add-token")]
        public async Task<IActionResult> AddDeviceToken(string revenueCenterId, List<AddDeviceTokenDto> tokens)
        {

            var addResult = await _service.RevenueCenterService.AddToken(revenueCenterId, tokens);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPut("update-revenueCenter")]
        public async Task<IActionResult> UpdateRevenueCenter(string revenueCenterId, UpdateRevenueCenterDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.RevenueCenterService.UpdateRevenueCenter(loggedInUser, revenueCenterId, model);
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
        public async Task<IActionResult> ToggleRevenueCenter(string revenueCenterId)
        {
            var updateResult = await _service.RevenueCenterService.ToggleRevenueCenter(revenueCenterId);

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
