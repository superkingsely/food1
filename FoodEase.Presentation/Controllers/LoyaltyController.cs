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
    public class LoyaltyController : ControllerBase
    {
        private readonly IServiceManager _service;

        public LoyaltyController(IServiceManager service)
        {
            _service = service;
        }


        [HttpPost("loyalty-config")]
        public async Task<IActionResult> AddLoyaltyConfig(AddLoyaltyConfigDto model)
        {

            var addResult = await _service.LoyaltyService.AddLoyaltyConfig(model, true);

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
    

        [HttpGet("get-config-by-restaurant")]
        public async Task<IActionResult> GetLoyaltyConfigByRes(string restaurantId)
        {
            var loyalty = await _service.LoyaltyService.GetAllLoyaltyConfigByRes(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, loyalty.Data));
        }

         [HttpGet("get-config-by-revCenter")]
        public async Task<IActionResult> GetLoyaltyConfigByRevCenter(string restaurantId, string revenueCenterId)
        {
            var loyalty = await _service.LoyaltyService.GetAllLoyaltyConfigByRevCenter(restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, loyalty.Data));
        }
        
        [HttpPut("update-loyalty-config")]
        public async Task<IActionResult> UpdateLoyaltyConfig(string loyaltyConfigId, UpdateLoyaltyConfigDto model)
        {
            var result = await _service.LoyaltyService.UpdateLoyaltyConfig(loyaltyConfigId, model);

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

        [HttpPatch("toggle-config")]
        public async Task<IActionResult> ToggleLoyaltyConfig(string loyaltyId)
        {
            var updateResult = await _service.LoyaltyService.ToggleLoyaltyConfig(loyaltyId);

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


        [HttpGet("get-loyalty-by-id")]
        public async Task<IActionResult> GetLoyaltyById(string loyaltyId)
        {
            var getResult = await _service.LoyaltyService.GetLoyalty(loyaltyId, false);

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

        [HttpGet("get-loyalty-by-customer")]
        public async Task<IActionResult> GetLoyaltyByCustomer(string customerId, string restaurantId)
        {
            var getResult = await _service.LoyaltyService.GetLoyaltyByCustomer(restaurantId, customerId, false);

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

        [HttpGet("get-loyalty-by-restaurant")]
        public async Task<IActionResult> GetLoyaltyByRes(string restaurantId)
        {
            var loyalty = await _service.LoyaltyService.GetAllLoyaltyByRes(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, loyalty.Data));
        }

        // [HttpPost("create-loyalty")]
        // public async Task<IActionResult> AddLoyalty(AddLoyaltyDto model)
        // {

        //     var addResult = await _service.LoyaltyService.AddLoyalty(model, true);

        //     if (addResult.Status == ResponseStatus.Success)
        //     {
        //         return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
        //     }
        //     else
        //     {
        //         ModelState.AddModelError("Failed", addResult.Message);
        //         return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
        //     }
        // }

        

        [HttpPut("update-loyalty")]
        public async Task<IActionResult> UpdateLoyalty(string loyaltyId, UpdateLoyaltyDto model)
        {
            var result = await _service.LoyaltyService.UpdateLoyalty(loyaltyId, model);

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


        [HttpPatch("toggle-loyalty")]
        public async Task<IActionResult> ToggleLoyalty(string loyaltyId)
        {
            var updateResult = await _service.LoyaltyService.ToggleLoyalty(loyaltyId);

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
