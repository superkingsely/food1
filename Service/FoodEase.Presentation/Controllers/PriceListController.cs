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
    public class PriceListController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PriceListController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetPriceLists()
        {
            var priceList = await _service.PriceListService.GetAllPriceLists();

            return Ok(ResponseBuilder.BuildResponse(null, priceList.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetPriceListsByRestaurant(string restaurantId)
        {
            var priceList = await _service.PriceListService.GetAllPriceListsByRestaurant(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, priceList.Data));
        }

        [HttpGet("list-all-selectable")]
        public async Task<IActionResult> GetAllSelectable(string restaurantId)
        {
            var priceList = await _service.PriceListService.GetAllSelectable(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, priceList.Data));
        }

        [HttpGet("items-by-price-list")]
        public async Task<IActionResult> ItemsByPriceList(string restaurantId, string revenueCenterId, string priceListId)
        {
            var priceList = await _service.PriceListService.GetAllItemsByPriceList(restaurantId,priceListId, revenueCenterId, true);
            var packages = await _service.PriceListService.GetAllPackagesByPriceList(restaurantId,priceListId, revenueCenterId, true);
            var parents = await _service.PriceListService.GetAllParentsByPriceList(restaurantId,priceListId, revenueCenterId, true);

            var mappedResult = priceList.Data;
            var mappedResultPackage = packages.Data;
            var mappedResultParent = parents.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPriceListById(string priceListId)
        {
            var getResult = await _service.PriceListService.GetPriceList(priceListId, false);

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

        [HttpPost("create-price-list")]
        public async Task<IActionResult> AddPriceList(AddPriceListDto model)
        {

            var addResult = await _service.PriceListService.AddPriceList(model, true);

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

        [HttpPut("update-price-list")]
        public async Task<IActionResult> UpdatePriceList(string priceListId, UpdatePriceListDto model)
        {
            var result = await _service.PriceListService.UpdatePriceList(priceListId, model);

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
        public async Task<IActionResult> TogglePriceList(string priceListId)
        {
            var updateResult = await _service.PriceListService.TogglePriceList(priceListId);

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
