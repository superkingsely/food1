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
    public class OrderLogController : ControllerBase
    {
        private readonly IServiceManager _service;

        public OrderLogController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("all-logs")]
        public async Task<IActionResult> GetOrderLogs([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var OrderLogs = await _service.OrderLogService.GetAllOrderLogs(model, restaurantId, revenueCenterId);

            //var stock = await _service.ItemStoreLocationService.TakeStock(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, OrderLogs.Data));
        }
        
        [HttpGet("logs-by-order")]
        public async Task<IActionResult> GetOrderByLogs([FromQuery] DateFilter model, string restaurantId, string slug, string revenueCenterId)
        {
            var OrderLogs = await _service.OrderLogService.GetLogsByOrder(model, slug, restaurantId, revenueCenterId);
            
            //var stock = await _service.ItemStoreLocationService.TakeStock(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, OrderLogs.Data));
        }

        
    }
}

