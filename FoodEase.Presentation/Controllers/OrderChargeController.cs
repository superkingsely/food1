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
    public class OrderChargeController : ControllerBase
    {
        private readonly IServiceManager _service;

        public OrderChargeController(IServiceManager service)
        {
            _service = service;
        }

        
        [HttpGet("list-all")]
        public async Task<IActionResult> GetOrderCharges()
        {
            var OrderCharge = await _service.OrderChargeService.GetAllOrderCharge();

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharge.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetOrderChargesByRestaurant(string restaurantId)
        {
            var OrderCharges = await _service.OrderChargeService.GetAllOrderChargesByRestaurant(restaurantId, false);
        

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharges));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-rev-center")]
        public async Task<IActionResult> GetOrderChargesByRevenueCenter(string revenueCenterId)
        {
            var OrderCharges = await _service.OrderChargeService.GetAllOrderChargesByRevCenterId(revenueCenterId, false);
        

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharges));
        }

        [AllowAnonymous]
        [HttpGet("list-active-by-rev-center")]
        public async Task<IActionResult> GetActiveOrderChargesByRevenueCenter(string restaurantId, string revCenterId, string sourceId)
        {
            var OrderCharges = await _service.OrderChargeService.GetActiveOrderChargesByRevCenterId(restaurantId, revCenterId, sourceId,false);
        

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharges));
        }

        [AllowAnonymous]
        [HttpGet("whatsapp-list-charges")]
        public async Task<IActionResult> WhatsappActiveOrderChargesByRevenueCenter(string restaurantId, string revCenterId, string sourceId, string serviceType)
        {
            var OrderCharges = await _service.OrderChargeService.WhatsappActiveCharges(restaurantId, revCenterId, sourceId, serviceType,false);
        

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharges));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-source")]
        public async Task<IActionResult> GetOrderChargesBySource(string restaurantId, string revCenterId, string sourceId)
        {
            var OrderCharges = await _service.OrderChargeService.GetAllOrderChargesBySource(restaurantId, revCenterId, sourceId, false);
        

            return Ok(ResponseBuilder.BuildResponse(null, OrderCharges));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetOrderChargeById(string OrderChargeId)
        {
            var getResult = await _service.OrderChargeService.GetOrderCharge(OrderChargeId, false);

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

        [HttpPost("create-OrderCharge")]
        public async Task<IActionResult> AddOrderCharge(AddOrderChargeDto model)
        {

            var addResult = await _service.OrderChargeService.AddOrderCharge(model, true);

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

        [HttpPatch("toggle")]
        public async Task<IActionResult> ToggleOrderCharge(string OrderChargeId)
        {
            var updateResult = await _service.OrderChargeService.ToggleOrderCharge(OrderChargeId);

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
