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
    public class StoreLocationController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StoreLocationController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetStoreLocations()
        {
            var storeLocation = await _service.StoreLocationService.GetAllStoreLocations();

            return Ok(ResponseBuilder.BuildResponse(null, storeLocation.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStoreLocationsByRestaurant(string restaurantId)
        {
            var storeLocation = await _service.StoreLocationService.GetAllStoreLocationsByRestaurant(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, storeLocation.Data));
        }

        [HttpGet("list-all-by-revenuecenter")]
        public async Task<IActionResult> GetStoreLocationsByRev(string revenueCenterId)
        {
            var storeLocation = await _service.StoreLocationService.GetAllStoreLocationsByRevCenter(revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, storeLocation.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStoreLocationById(string storeLocationId)
        {
            var getResult = await _service.StoreLocationService.GetStoreLocation(storeLocationId, false);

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

        [HttpPost("create-storelocation")]
        public async Task<IActionResult> AddStoreLocation(AddStoreLocationDto model)
        {

            var addResult = await _service.StoreLocationService.AddStoreLocation(model, true);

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

        [HttpPut("update-storelocation")]
        public async Task<IActionResult> UpdateStoreLocation(string storeLocationId, UpdateStoreLocationDto model)
        {
            var result = await _service.StoreLocationService.UpdateStoreLocation(storeLocationId, model);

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
        public async Task<IActionResult> ToggleStoreLocation(string storeLocationId)
        {
            var updateResult = await _service.StoreLocationService.ToggleStoreLocation(storeLocationId);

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
