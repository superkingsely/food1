using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class RestaurantController : ControllerBase
    {
        private readonly IServiceManager _service;

        public RestaurantController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetRestaurants()
        {
        
            var restaurants = await _service.RestaurantService.GetAllRestaurants();

            return Ok(ResponseBuilder.BuildResponse(null, restaurants.Data));
        }

        [HttpGet("list-whatsapp")]
        public async Task<IActionResult> GetWhatsappRestaurants()
        {

            var restaurants = await _service.RestaurantService.GetWhatsappRestaurants();

            return Ok(ResponseBuilder.BuildResponse(null, restaurants.Data));
        }

        [AllowAnonymous]
        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetRestaurantById(string restaurantId)
        {
            var getResult = await _service.RestaurantService.GetRestaurant(restaurantId, false);

            if(getResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }

        [HttpGet("get-feature-items")]
        public async Task<IActionResult> GetFeaturedItems(string restaurantId)
        {
            var getResult = await _service.RestaurantService.GetFeaturedItems(restaurantId, false);

            if(getResult.Status == ResponseStatus.NotFound)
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
        [HttpPost("create-restaurant")]
        public async Task<IActionResult> AddRestaurant(AddRestaurantDto model)
        {

            var addResult = await _service.RestaurantService.AddRestaurant(model, true);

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

        [HttpPost("res-email")]
        public async Task<IActionResult> ResEmail(string orderId)
        {

            var addResult = await _service.OrderEmailService.TestEmail(orderId, false);

            return Ok(ResponseBuilder.BuildResponse(null, addResult));

            // if (addResult.Status == ResponseStatus.Success)
            // {
            //     return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            // }
            // else
            // {
            //     ModelState.AddModelError("Failed", addResult.Message);
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }
        }

        [HttpPost("add-whatsapp-feature-items")]
        public async Task<IActionResult> AddFeaturedItems(string restaurantId)
        {
            var addResult = await _service.RestaurantService.AddFeaturedItems(restaurantId, true);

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

        [HttpPut("update-restaurant")]
        public async Task<IActionResult> UpdateRestaurant(string restaurantId, UpdateRestaurantDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var result = await _service.RestaurantService.UpdateRestaurant(loggedInUser, restaurantId, model);

            if(result.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPut("update-Image")]
        public async Task<IActionResult> UpdateRestaurantImage(string restaurantId, UpdateRestaurantImageDto model)
        {
            var result = await _service.RestaurantService.UpdateRestaurantImage(restaurantId, model);

            if(result.Status == ResponseStatus.Success)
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
        public async Task<IActionResult> ToggleRestaurant(string restaurantId)
        {
            var updateResult = await _service.RestaurantService.ToggleRestaurant(restaurantId);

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

        [HttpPatch("disable-kds")]
        public async Task<IActionResult> DisableKDS(string restaurantId)
        {
            var updateResult = await _service.RestaurantService.DisableKDS(restaurantId);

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

        [AllowAnonymous]
        [HttpPatch("work-hours")]
        public async Task<IActionResult> WorkHours(string restaurantId)
        {
            var updateResult = await _service.RestaurantService.WorkHours(restaurantId);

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

        [HttpGet("GetDashboardSalesChart")]
        public async Task<IActionResult> GetDashboardSalesChart([Required] DateTime todayDate, [Required] string restaurantId, string revenueCenterId)
        {
            var result = await _service.RestaurantService.NewGetDashboardSalesChart(todayDate, restaurantId, revenueCenterId);
            
            return Ok(ResponseBuilder.BuildResponse<object>(null, result));
        }

        [HttpPost("initiate-work-hours-job")]
        [ProducesResponseType(typeof(GlobalResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> WorkHoursJob(string restaurantId)
        {
            await _service.RestaurantService.InitiateUpdateWrkHrs(restaurantId); 

            return Ok(ResponseBuilder.BuildResponse(null, "Done"));
        }

        [HttpPost("stop-work-hours-job")]
        [ProducesResponseType(typeof(GlobalResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> StopPastAppointmentsCron()
        {
            await _service.RestaurantService.StopJobForWrkHrs(); 

            return Ok(ResponseBuilder.BuildResponse(null, "Done"));
        }
    }
}
