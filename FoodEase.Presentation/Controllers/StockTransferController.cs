using Entities.DataTransferObjects;
using Entities.NonDbModels;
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
    public class StockTransferController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StockTransferController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStockTransfers([FromQuery] DateFilter model,string restaurantId)
        {
            var StockTransfer = await _service.StockTransferService.GetAllStockTransfersByRestaurant(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, StockTransfer.Data));
        }

        [HttpGet("list-all-in-transit")]
        public async Task<IActionResult> GetCompleted([FromQuery] DateFilter model,string restaurantId)
        {
            var StockTransfer = await _service.StockTransferService.GetAllInTransit(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, StockTransfer.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStockTransferById(string stockTransferId)
        {
            var getResult = await _service.StockTransferService.GetStockTransfer(stockTransferId, false);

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

        [HttpPost("create-stock-transfer")]
        public async Task<IActionResult> AddStockTransfer(CreateStockTransferDto model)
        {

            // var claimRestaurantId = HttpContext.User.FindFirstValue("RestaurantId");
            // if (claimRestaurantId is null)
            // {
            //     ModelState.AddModelError("Unauthorized", $"You do not have permission to make this request");
            //     return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }


            var addResult = await _service.StockTransferService.AddStockTransfer(model, true);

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

        [HttpPut("update-stock-transfer")]
        public async Task<IActionResult> UpdateStockTransfer(string stockTransferId, UpdateStockTransferDto model)
        {
            var result = await _service.StockTransferService.UpdateStockTransfer(stockTransferId, model);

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

        [HttpPut("approve-stock-transfer")]
        public async Task<IActionResult> ApproveStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {
            var check =  await _service.StockTransferService.GetStockTransfer(stockTransferId, false);
            if (check.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", check.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            // var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // if (loggedInUser == check.Data.UserId)
            // {
            //     ModelState.AddModelError("UnprocessableEntity", "You Cannot Approve A Transfer You Initiated");
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }
            var result = await _service.StockTransferService.AcceptStockTransfer(stockTransferId, model);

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

        [HttpPut("reject-stock-transfer")]
        public async Task<IActionResult> RejectStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {
            var result = await _service.StockTransferService.RejectStockTransfer(stockTransferId, model);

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

        [HttpPut("complete-stock-transfer")]
        public async Task<IActionResult> CompleteStockTransfer(string stockTransferId, ApproveStockTransferDto model)
        {

            var check =  await _service.StockTransferService.GetStockTransfer(stockTransferId, true);
            if (check.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", check.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            // var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // if (loggedInUser == check.Data.UserId)
            // {
            //     ModelState.AddModelError("UnprocessableEntity", "You Cannot Approve A Transfer You Initiated");
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }
            var result = await _service.StockTransferService.CompleteStockTransfer(stockTransferId, model);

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
        public async Task<IActionResult> ToggleStockTransfer(string StockTransferId)
        {
            var updateResult = await _service.StockTransferService.ToggleStockTransfer(StockTransferId);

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
