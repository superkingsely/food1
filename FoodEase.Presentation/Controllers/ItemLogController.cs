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
    public class ItemLogController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ItemLogController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("all-logs")]
        public async Task<IActionResult> GetItemLogs([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var ItemLogs = await _service.ItemLogService.GetAllItemLogs(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, ItemLogs.Data));
        }
        
        [HttpGet("get-logs-by-Item")]
        public async Task<IActionResult> GetItemByLogs([FromQuery] DateFilter model, string restaurantId, string itemId, string revenueCenterId)
        {
            var ItemLogs = await _service.ItemLogService.GetLogsByItem(model, itemId, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, ItemLogs.Data));
        }

        
    }
}

