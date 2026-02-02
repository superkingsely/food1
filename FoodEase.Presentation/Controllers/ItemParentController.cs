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
    public class ItemParentController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemParentController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetItemParents()
        {
            var itemParent = await _service.ItemParentService.GetAllParents();

            return Ok(ResponseBuilder.BuildResponse(null, itemParent.Data));
        }
        
        [HttpGet("list-all-by-revenue-center")]
        public async Task<IActionResult> GetItemParentsByRevCenter(string restaurantId,string revenueCenterId)
        {
            var itemParent = await _service.ItemParentService.GetAllItemParentsByRevCenter(restaurantId,revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, itemParent.Data));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemParentById(string itemParentId)
        {
            var getResult = await _service.ItemParentService.GetItemParent(itemParentId, false);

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

        [HttpPost("create-itemParent")]
        public async Task<IActionResult> AddItemParent(AddItemParentDtoV2 model)
        {

            var addResult = await _service.ItemParentService.AddItemParent(model, true);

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

        [HttpPost("create-multiple")]
        public async Task<IActionResult> AddMultiItemParent(List<AddItemParentDto> model)
        {

            var addResult = await _service.ItemParentService.AddMultipleItemParent(model, true);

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

        // [HttpPost("add-to-rev-centers")]
        // public async Task<IActionResult> AddMultiItemParentToRevs(AddItemParentDto model)
        // {

        //     var addResult = await _service.ItemParentService.AddItemParentToRevs(model, true);

        //     if (addResult.Status == ResponseStatus.Success)
        //     {
        //         return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
        //     }
        //     else
        //     {
        //         ModelState.AddModelError("Failed", addResult.Message);
        //         return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
        //     }
        // }

        [HttpPatch("add-item-to-parent")]
        public async Task<IActionResult> AddItemToParent(string itemParentId, List<AddParentItemDto> model)
        {

            var addResult = await _service.ItemParentService.AddItemToParent(itemParentId, model, true);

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

        [HttpPatch("add-recipe-to-parent")]
        public async Task<IActionResult> AddItemToParent(string itemParentId, List<AddParentRecipeDto> model)
        {

            var addResult = await _service.ItemParentService.AddRecipeToParent(itemParentId, model, true);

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

        [HttpPost("add-slide-images")]
        public async Task<IActionResult> AddSlideImages(string itemParentId, List<AddSlideImageDto> images)
        {

            var addResult = await _service.ItemParentService.AddParentSlideImages(itemParentId, images);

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

        [HttpPatch("update-images")]
        public async Task<IActionResult> UpdateSlideImages(string itemParentId, MigParentImages model)
        {

            var addResult = await _service.ItemParentService.MigParentImages(itemParentId, model);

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

        [HttpPut("update-itemParent")]
        public async Task<IActionResult> UpdateItemParent(string itemParentId, UpdateParentItemDto model)
        {
            var result = await _service.ItemParentService.UpdateItemParent(itemParentId, model);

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
        public async Task<IActionResult> ToggleItemParent(string itemParentId)
        {
            var updateResult = await _service.ItemParentService.ToggleItemParent(itemParentId);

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
