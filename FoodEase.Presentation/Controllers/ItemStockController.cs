using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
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
    public class ItemStockController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemStockController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetItemStoreLocations()
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.GetAllItemStoreLocations();

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetItemStoreLocationsByRestaurant(string restaurantId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.GetAllItemStoreLocationsByRestaurant(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpGet("list-stock")]
        public async Task<IActionResult> GetItemStock(string restaurantId, string storeLocationId, string itemGroup)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.GetAllItemStock(restaurantId, storeLocationId, itemGroup);
            //await _service.ItemStoreLocationService.TakeStock(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpGet("shift-item-stock")]
        public async Task<IActionResult> ShiftItemStock(string restaurantId, string revCenterId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.ShiftItemStock(restaurantId, revCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpGet("stock-take-items")]
        public async Task<IActionResult> GetStockTakeItems(string restaurantId, string storeLocationId )
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.StockTakeItems(restaurantId, storeLocationId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpGet("transformation-items")]
        public async Task<IActionResult> GetTransformationItems(string restaurantId, string storeLocationId )
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.TransformationItems(restaurantId, storeLocationId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemStoreLocationById(string itemStoreLocationId)
        {
            var getResult = await _service.ItemStoreLocationService.GetItemStoreLocation(itemStoreLocationId, false);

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

        [HttpPost("add-to-stock")]
        public async Task<IActionResult> AddToStock(string restaurantId, string revCenterId)
        {
            var addResult = await _service.ItemService.AddtoStock(restaurantId, revCenterId, true);
           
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

        [HttpPost("fix-items")]
        public async Task<IActionResult> FixItems(string restaurantId)
        {
            var addResult = await _service.ItemService.FixItems(restaurantId, true);
           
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

        [HttpPost("fix-recipes")]
        public async Task<IActionResult> Fixrecipes(string restaurantId)
        {
            var addResult = await _service.ItemService.FixRecipes(restaurantId, "", true);
           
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

        [HttpPost("delete-multi")]
        public async Task<IActionResult>DeleteMulti()
        {
            var addResult = await _service.ItemService.DeleteMulti(true);
           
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

        [HttpPost("create-in-location")]
        public async Task<IActionResult> CreateInLocation(string itemId, double quantity, string uomId, string uomrId, string locationId, string restaurantId)
        {
            var addResult = await _service.ItemStoreLocationService.CreateItemInLocation(itemId, quantity, uomId, uomrId, locationId, restaurantId, true);
           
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

        // [HttpPost("create-ItemStoreLocation")]
        // public async Task<IActionResult> AddItemStoreLocation(AddItemStoreLocationDto model)
        // {

        //     var addResult = await _service.ItemStoreLocationService.AddItemStoreLocation(model, true);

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

        [HttpPut("update-ItemStoreLocation")]
        public async Task<IActionResult> UpdateItemStoreLocation(string itemStoreLocationId, UpdateItemStoreLocationDto model)
        {
            var result = await _service.ItemStoreLocationService.UpdateItemStoreLocation(itemStoreLocationId, model);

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
        public async Task<IActionResult> ToggleItemStoreLocation(string itemStoreLocationId)
        {
            var updateResult = await _service.ItemStoreLocationService.ToggleItemStoreLocation(itemStoreLocationId);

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


        [HttpGet("check-iuom")]
        public async Task<IActionResult> CheckIUOM(string restaurantId, string revId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.CheckIUOM(restaurantId, revId, true);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpPatch("fix-location")]
        public async Task<IActionResult> FixLocation(string restaurantId, string locationId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.FixLocation(restaurantId, locationId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpPatch("fix-iuom")]
        public async Task<IActionResult> FixIUom(string restaurantId, string revCenterId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.FixIUom(restaurantId, revCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [AllowAnonymous]
        [HttpPost("low-stock-test")]
        public async Task<IActionResult> LowStockTest(string restaurantId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.LowStockNotif(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [AllowAnonymous]
        [HttpPost("admin-low-stock-test")]
        public async Task<IActionResult> AdminLowStockTest(string restaurantId)
        {
            var itemStoreLocation = await _service.ItemStoreLocationService.AdminLowStockNotif(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, itemStoreLocation.Data));
        }

        [HttpPatch("low-stock-notif")]
        public async Task<IActionResult> LowStockNotif(string restaurantId)
        {
            await _service.ItemStoreLocationService.InitilizeStockNotif(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, "Stock Notification Job Activated"));
        }
    }
}
