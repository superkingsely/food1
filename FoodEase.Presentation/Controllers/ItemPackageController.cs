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
    public class ItemPackageController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemPackageController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetItemPackages()
        {
            var itemPackage = await _service.ItemPackageService.GetAllPackages();

            return Ok(ResponseBuilder.BuildResponse(null, itemPackage.Data));
        }

        [HttpGet("list-all-by-revenue-center")]
        public async Task<IActionResult> GetItemPackageByRevCenter(string restaurantId, string revenueCenterId)
        {
            var itemParent = await _service.ItemPackageService.GetAllItemPackageByRevCenter(restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, itemParent.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemPackageById(string itemPackageId)
        {
            var getResult = await _service.ItemPackageService.GetItemPackage(itemPackageId, false);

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

        [HttpPost("create-itemPackage")]
        public async Task<IActionResult> AddItemPackage(AddItemPackageDtoV2 model)
        {

            var addResult = await _service.ItemPackageService.AddItemPackage(model, true);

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
        public async Task<IActionResult> AddMultiItemPackage(List<AddItemPackageDto> model)
        {

            var addResult = await _service.ItemPackageService.AddMultipleItemPackage(model, true);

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
        // public async Task<IActionResult> AddMultiItemPackageToRevs(AddItemPackageDto model)
        // {

        //     var addResult = await _service.ItemPackageService.AddItemPackageToRevs(model, true);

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

        [HttpPatch("add-item-to-package")]
        public async Task<IActionResult> AddItemToPackage(string itemPackageId, List<AddPackageItemDto> model)
        {

            var addResult = await _service.ItemPackageService.AddItemToPackage(itemPackageId, model, true);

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

        [HttpPatch("add-parent-to-package")]
        public async Task<IActionResult> AddParentToPackage(string itemPackageId, List<AddPackageParentItemDto> model)
        {

            var addResult = await _service.ItemPackageService.AddParentItemToPackage(itemPackageId, model, true);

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

        [HttpPatch("add-recipe-to-package")]
        public async Task<IActionResult> AddRecipeToPackage(string itemPackageId, List<AddPackageRecipeItemDto> model)
        {

            var addResult = await _service.ItemPackageService.AddRecipeItemToPackage(itemPackageId, model, true);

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
        public async Task<IActionResult> AddSlideImages(string itemPackageId, List<AddSlideImageDto> images)
        {

            var addResult = await _service.ItemPackageService.AddPackageSlideImages(itemPackageId, images);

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
        public async Task<IActionResult> UpdateSlideImages(string itemPackageId, MigPackageImages model)
        {

            var addResult = await _service.ItemPackageService.MigSlideImages(itemPackageId, model);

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

        [HttpPut("update-itemPackage")]
        public async Task<IActionResult> UpdateItemPackage(string itemPackageId, UpdatePackageItemDto model)
        {
            var result = await _service.ItemPackageService.UpdateItemPackage(itemPackageId, model);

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
        public async Task<IActionResult> ToggleItemPackage(string itemPackageId)
        {
            var updateResult = await _service.ItemPackageService.ToggleItemPackage(itemPackageId);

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
