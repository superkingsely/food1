using Entities.DatabaseModels;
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
    public class StockRequestController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StockRequestController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStockRequests([FromQuery] DateFilter model,string restaurantId)
        {
            var StockRequest = await _service.StockRequestService.GetAllStockRequestsByRestaurant(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, StockRequest.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStockRequestById(string stockRequestId)
        {
            var getResult = await _service.StockRequestService.GetStockRequest(stockRequestId, false);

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

        [HttpGet("RequisitionTypes")]
        public async Task<IActionResult> ListAll()
        {
            return Ok(ResponseBuilder.BuildResponse(null, await Task.Run(() => Enum.GetNames<RequisitionTypes>())));
        }

        [HttpPost("create-stock-request")]
        //[CustomAuthorizer("Can Create And Approve Stock Request", AuthorizationCheckType.AuthorizeByRole)]
        public async Task<IActionResult> AddStockRequest(AddStockRequestDto model)
        {

            // var claimRestaurantId = HttpContext.User.FindFirstValue("RestaurantId");
            // if (claimRestaurantId is null)
            // {
            //     ModelState.AddModelError("Unauthorized", $"You do not have permission to make this request");
            //     return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }


            var addResult = await _service.StockRequestService.AddStockRequest(model, true);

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

        [HttpPut("update-stock-request")]
        public async Task<IActionResult> UpdateStockRequest(string stockRequestId, UpdateStockRequestDto model)
        {
            var result = await _service.StockRequestService.UpdateStockRequest(stockRequestId, model);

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

        [HttpPut("approve-stock-request")]
        public async Task<IActionResult> ApproveStockRequest(string stockRequestId, ApproveStockRequestDto model)
        {
            var checkForStockRequest = await _service.StockRequestService.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForStockRequest.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (loggedInUser == checkForStockRequest.Data.RequestedById)
            {
                ModelState.AddModelError("UnprocessableEntity", "You Cannot Approve A Request You Initiated");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>( ModelState, null));
            }
            var result = await _service.StockRequestService.AcceptStockRequest(stockRequestId, model);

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

        [HttpPut("reject-stock-request")]
        public async Task<IActionResult> RejectStockRequest(string stockRequestId, StockRequestRemarkDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.RejectedById = loggedInUser;
            
            var result = await _service.StockRequestService.RejectStockRequest(stockRequestId, model);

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

        [HttpPatch("save-draft")]
         public async Task<IActionResult> SaveDraft(string stockRequestId, UpdateStockRequestDto model)
        {
            var checkForStockRequest = await _service.StockRequestService.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForStockRequest.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (loggedInUser != checkForStockRequest.Data.RequestedById)
            {
                ModelState.AddModelError("UnprocessableEntity", "You do not have permission to update this request because you did not initiate it");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>( ModelState, null));
            }
            var result = await _service.StockRequestService.SaveDraft(stockRequestId, model);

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

        [HttpPatch("make-pending")]
         public async Task<IActionResult> MakePending(string stockRequestId, EmailReceivers model)
        {
            var checkForStockRequest = await _service.StockRequestService.GetStockRequest(stockRequestId, true);

            if (checkForStockRequest.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForStockRequest.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (loggedInUser != checkForStockRequest.Data.RequestedById)
            {
                ModelState.AddModelError("UnprocessableEntity", "You do not have permission to update this request because you did not initiate it");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>( ModelState, null));
            }
            var result = await _service.StockRequestService.MakePending(stockRequestId, model);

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
        public async Task<IActionResult> ToggleStockRequest(string stockRequestId)
        {
            var updateResult = await _service.StockRequestService.ToggleStockRequest(stockRequestId);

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
