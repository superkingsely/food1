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
    public class PurchaseReceiptController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PurchaseReceiptController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all")]
        public async Task<IActionResult> GetPurchaseReceipts([FromQuery] DateFilter model,string restaurantId)
        {
            var PurchaseReceipt = await _service.PurchaseReceiptService.GetAllPurchaseReceipt(model, restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, PurchaseReceipt.Data));
        }

        [HttpGet("list-all-office")]
        public async Task<IActionResult> GetOfficePurchaseReceipts([FromQuery] DateFilter model,string restaurantId, string vendorId, string storeLocationId)
        {
            var PurchaseReceipt = await _service.PurchaseReceiptService.GetAllPurchaseReceiptByVendor(model, restaurantId, vendorId, storeLocationId, false);

            return Ok(ResponseBuilder.BuildResponse(null, PurchaseReceipt.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPurchaseReceiptById(string purchaseReceiptId)
        {
            var getResult = await _service.PurchaseReceiptService.GetPurchaseReceipt(purchaseReceiptId, false);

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

        [HttpPost("create-PurchaseReceipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> AddPurchaseReceipt(CreatePurchaseReceiptDto model)
        {

            var addResult = await _service.PurchaseReceiptService.AddPurchaseReceipt(model, true);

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

        [HttpPut("update-PurchaseReceipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> UpdatePurchaseReceipt(string purchaseReceiptId, UpdatePurchaseReceiptDto model)
        {
            var result = await _service.PurchaseReceiptService.UpdatePurchaseReceipt(purchaseReceiptId, model);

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

        [HttpPatch("Update-Image")]
        //[CustomAuthorizer("Can Create And Approve Stock Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> UpdatePurchaseReceiptImage(string purchaseReceiptId, UpdateReceiptImageDto model)
        {
            var result = await _service.PurchaseReceiptService.UpdateReceiptImage(purchaseReceiptId, model);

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

        [HttpPut("approve-stock-receipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> ApprovePurchaseReceipt(string purchaseReceiptId, ApprovePurchaseReceipt model)
        {
            var checkForPurchaseReceipt = await _service.PurchaseReceiptService.GetPurchaseReceipt(purchaseReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForPurchaseReceipt.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            //var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            //model.LoggedInUser = loggedInUser;

            // if (loggedInUser == checkForPurchaseReceipt.Data.ReceivedById)
            // {
            //     ModelState.AddModelError("UnprocessableEntity", "You Cannot Approve A Receipt You Received");
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }
            
            var result = await _service.PurchaseReceiptService.ApprovePurchaseReceipt(purchaseReceiptId, model);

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

        [HttpPut("reject-stock-receipt")]
        //[CustomAuthorizer("Can Create And Approve Stock Receipt", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> RejectStockReceipt(string stockReceiptId, RejectPurchaseReceipt model)
        {
            var checkForPurchaseReceipt = await _service.PurchaseReceiptService.GetPurchaseReceipt(stockReceiptId, true);

            if (checkForPurchaseReceipt.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForPurchaseReceipt.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // if (loggedInUser == checkForPurchaseReceipt.Data.ReceivedById)
            // {
            //     ModelState.AddModelError("UnprocessableEntity", "You Cannot Reject A Receipt You Received");
            //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            // }

            var result = await _service.PurchaseReceiptService.RejectPurchaseReceipt(stockReceiptId, model);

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
        public async Task<IActionResult> TogglePurchaseReceipt(string purchaseReceiptId)
        {
            var updateResult = await _service.PurchaseReceiptService.TogglePurchaseReceipt(purchaseReceiptId);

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
