using Entities.DataTransferObjects;
using Entities.NonDbModels;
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
    public class ZenbedController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ZenbedController(IServiceManager service)
        {
            _service = service;
        }

    

        [HttpGet("get-rev-center-by-id")]
        public async Task<IActionResult> GetRevenueCenterById(string revenueCenterId)
        {
            var getResult = await _service.RevenueCenterService.GetZenbedCenter(revenueCenterId, false);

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

        [HttpGet("list-rev-centers-by-restaurant")]
        public async Task<IActionResult> GetRevenueCenterByRestaurant(string restaurantId)
        {
            var centers = await _service.RevenueCenterService.GetAllZendbedCentersByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [HttpGet("get-revenue")]
        public async Task<IActionResult> Revenue([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var result = await _service.ReportService.ZenbedRevenue(model,restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [HttpGet("get-member-orders")]
        public async Task<IActionResult> GetMemberOrder([FromQuery]DateFilter model, string restaurantId, string memberId)
        {
            var getResult = await _service.OrderService.GetOrdersByMember(model, restaurantId, memberId);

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

       
    }
}
