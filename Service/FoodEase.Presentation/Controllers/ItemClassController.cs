using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Hangfire;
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
    public class ItemClassController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemClassController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetItemClass()
        {
            var itemClass = await _service.ItemClassService.GetAllItemClass();

            return Ok(ResponseBuilder.BuildResponse(null, itemClass.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetItemClasssByRestaurant(string  restaurantId)
        {
            var itemClass = await _service.ItemClassService.GetAllItemClassByRestaurant(restaurantId, false);
            // await _service.ItemStoreLocationService.TakeStock(restaurantId);
            //await Task.Run(() => BackgroundJob.Enqueue(() => _service.ItemStoreLocationService.TakeStock(restaurantId)));
            return Ok(ResponseBuilder.BuildResponse(null, itemClass.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-revenuecenter")]
        public async Task<IActionResult> GetItemClassByRevenueCenter(string restaurantId, string revenueCenterId, string sourceId)
        {
            var itemClass = await _service.ItemClassService.GetAllClassByRevenueCenter(restaurantId, revenueCenterId, sourceId, false);

            return Ok(ResponseBuilder.BuildResponse(null, itemClass.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemClassById(string itemClassId)
        {
            var getResult = await _service.ItemClassService.GetItemClass(itemClassId, false);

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
        [HttpPost("create-itemclass")]
        public async Task<IActionResult> AddItemClass(AddItemClassDto model)
        {

            var addResult = await _service.ItemClassService.AddItemClass(model, true);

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
        [HttpPost("add-source")]
        public async Task<IActionResult> AddSource(string restaurantId, List<AddItemSourceDto> sources)
        {

            var addResult = await _service.ItemClassService.AddSource(restaurantId, sources);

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

        [HttpPut("update-itemclass")]
        public async Task<IActionResult> UpdateItemClass(string itemClassId, UpdateItemClassDto model)
        {
            var result = await _service.ItemClassService.UpdateItemClass(itemClassId, model);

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
        public async Task<IActionResult> ToggleItemClass(string itemClassId)
        {
            var updateResult = await _service.ItemClassService.ToggleItemClass(itemClassId);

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
