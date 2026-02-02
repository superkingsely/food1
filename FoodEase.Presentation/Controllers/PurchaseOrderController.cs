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
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PurchaseOrderController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPut("approve-purchase-order")]
        //[CustomAuthorizer("Can Approve Purchase Order", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> ApprovePurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model)
        {
            var checkForPurchaseOrder = await _service.PurchaseOrderService.GetPurchaseOrder(purchaseOrderId, true);

            if (checkForPurchaseOrder.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForPurchaseOrder.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var result = await _service.PurchaseOrderService.ApprovePurchaseOrder(purchaseOrderId, model);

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

        [HttpPut("reject-purchase-order")]
        //[CustomAuthorizer("Can Approve Purchase Order", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> RejectPurchaseOrder(string purchaseOrderId, ApprovePurchaseOrder model)
        {   
            var result = await _service.PurchaseOrderService.RejectPurchaseOrder(purchaseOrderId, model);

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

    
        [HttpGet("list-all")]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] DateFilter model,string restaurantId)
        {
            var PurchaseOrder = await _service.PurchaseOrderService.GetAllPurchaseOrder(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, PurchaseOrder.Data));
        }

        [HttpGet("list-all-approved")]
        public async Task<IActionResult> GetApprovedPurchaseOrders([FromQuery] DateFilter model,string restaurantId)
        {
            var PurchaseOrder = await _service.PurchaseOrderService.GetAllApprovedPurchaseOrder(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, PurchaseOrder.Data));
        }
        [HttpGet("list-all-completed")]
        public async Task<IActionResult> GetCompletedPurchaseOrders([FromQuery] DateFilter model,string restaurantId)
        {
            var PurchaseOrder = await _service.PurchaseOrderService.GetAllCompletedPurchaseOrder(model,restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, PurchaseOrder.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPurchaseOrderById(string purchaseOrderId)
        {
            var getResult = await _service.PurchaseOrderService.GetPurchaseOrder(purchaseOrderId, false);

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

        // [HttpPost("create-PurchaseOrder")]
        // public async Task<IActionResult> AddPurchaseOrder(AddPurchaseOrderDto model)
        // {

        //     var addResult = await _service.PurchaseOrderService.AddPurchaseOrder(model, true);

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

        [HttpPut("update-PurchaseOrder")]
        //[CustomAuthorizer("Can Approve Purchase Order", AuthorizationCheckType.AuthorizeByUser)]
        public async Task<IActionResult> UpdatePurchaseOrder(string purchaseOrderId, UpdatePurchaseOrderDto model)
        {
            var result = await _service.PurchaseOrderService.UpdatePurchaseOrder(purchaseOrderId, model);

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
        public async Task<IActionResult> TogglePurchaseOrder(string purchaseOrderId)
        {
            var updateResult = await _service.PurchaseOrderService.TogglePurchaseOrder(purchaseOrderId);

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

        [HttpPatch("draft")]
        public async Task<IActionResult> DraftPurchaseOrder(string purchaseOrderId)
        {
            var updateResult = await _service.PurchaseOrderService.DraftPurchaseOrder(purchaseOrderId);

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
