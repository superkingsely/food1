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
    public class ItemPreparationAreaController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemPreparationAreaController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetItemPreparationAreas()
        {
            var itemPreparationAreas = await _service.ItemPreparationAreaService.GetAllPreparationAreas();

            return Ok(ResponseBuilder.BuildResponse(null, itemPreparationAreas.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetItemPreparationAreasByRestaurant(string  restaurantId)
        {
            var itemPreparationAreas = await _service.ItemPreparationAreaService.GetAllItemPreparationAreasByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, itemPreparationAreas.Data));
        }

        [HttpGet("list-all-by-revenuecenter")]
        public async Task<IActionResult> GetPrepAreaByRevenueCenter(string revenueCenterId)
        {
            var ItemPreparationAreas = await _service.ItemPreparationAreaService.GetAllItemPreparationAreasByRevenueCenter(revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, ItemPreparationAreas.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemPreparationAreaById(string itemPreparationAreaId)
        {
            var getResult = await _service.ItemPreparationAreaService.GetItemPreparationArea(itemPreparationAreaId, false);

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

        [HttpPost("create-itempreparationarea")]
        public async Task<IActionResult> AddItemPreparationArea(AddItemPreparationAreaDto model)
        {

            var addResult = await _service.ItemPreparationAreaService.AddItemPreparationArea(model, true);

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

        [HttpPut("update-itempreparationarea")]
        public async Task<IActionResult> UpdateItemPreparationArea(string itemPreparationAreaId, UpdateItemPreparationAreaDto model)
        {
            var result = await _service.ItemPreparationAreaService.UpdateItemPreparationArea(itemPreparationAreaId, model);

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
        public async Task<IActionResult> ToggleItemPrepArea(string itemPreparationAreaId)
        {
            var updateResult = await _service.ItemPreparationAreaService.ToggleItemPrepArea(itemPreparationAreaId);

            if (updateResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", updateResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data.IsActive));
            }
        }


        [HttpDelete("remove-itempreparationarea")]
        public async Task<IActionResult> RemoveItemPreparationArea(string itemPreparationAreaId)
        {
            var deleteResult = await _service.ItemPreparationAreaService.RemoveItemPreparationArea(itemPreparationAreaId);

            if (deleteResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", deleteResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, deleteResult.Message));
            }
        }
    }
}
