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
    public class StockTransferReceiptController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StockTransferReceiptController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStockTransferReceipts([FromQuery] DateFilter model,string restaurantId)
        {
            var stockTransferReceipt = await _service.StockTransferReceiptService.GetAllStockTransferReceiptsByRestaurant(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, stockTransferReceipt.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStockTransferReceiptById(string stockTransferReceiptId)
        {
            var getResult = await _service.StockTransferReceiptService.GetStockTransferReceipt(stockTransferReceiptId, false);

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

        [HttpGet("gen-STR-ID")]
        public async Task<IActionResult> GenerateSTRId(string restaurantId)
        {
            var getResult = await _service.StockTransferReceiptService.GenId(restaurantId, false);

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

        [HttpGet("get-by-str-id")]
        public async Task<IActionResult> GetSTRId(string sTRId)
        {
            var getResult = await _service.StockTransferReceiptService.GetBySTRId(sTRId, false);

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

        [HttpPost("create-stock-transfer-receipt")]
        public async Task<IActionResult> AddStockTransferReceipt(AddStockTransferReceiptDto model)
        {

            // var claimRestaurantId = HttpContext.User.FindFirstValue("RestaurantId");
            // if (claimRestaurantId is null)
            // {
            //     ModelState.AddModelError("Unauthorized", $"You do not have permission to make this request");
            //     return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }


            var addResult = await _service.StockTransferReceiptService.AddStockTransferReceipt(model, true);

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

        [HttpPut("update-stock-transfer-receipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Transfer Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> UpdateStockTransferReceipt(string stockTransferReceiptId, UpdateStockTransferReceiptDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.UserId = loggedInUser;
            var result = await _service.StockTransferReceiptService.UpdateStockTransferReceipt(stockTransferReceiptId, model);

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

        [HttpPut("approve-stock-transfer-receipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Transfer Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> ApproveStockTransferReceipt(string StockTransferReceiptId, AcceptStockTransferReceiptDto model)
        {
            var checkForStockTransferReceipt = await _service.StockTransferReceiptService.GetStockTransferReceipt(StockTransferReceiptId, true);

            if (checkForStockTransferReceipt.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForStockTransferReceipt.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (loggedInUser == checkForStockTransferReceipt.Data.ReceivedById)
            {
                ModelState.AddModelError("UnprocessableEntity", "You Cannot Approve A Receipt You Initiated");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>( ModelState, null));
            }
            var result = await _service.StockTransferReceiptService.AcceptStockTransferReceipt(StockTransferReceiptId, model);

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

        [HttpPatch("reject-stock-transfer-receipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Transfer Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> RejectStockTransferReceipt(string StockTransferReceiptId, RejectStockTransferDto model)
        {
            var result = await _service.StockTransferReceiptService.RejectStockTransferReceipt(StockTransferReceiptId, model);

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
        public async Task<IActionResult> ToggleStockTransferReceipt(string StockTransferReceiptId)
        {
            var updateResult = await _service.StockTransferReceiptService.ToggleStockTransferReceipt(StockTransferReceiptId);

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
