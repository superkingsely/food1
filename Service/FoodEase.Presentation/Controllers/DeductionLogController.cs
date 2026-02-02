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
    public class DeductionLogController : ControllerBase
    {
        private readonly IServiceManager _service;

        public DeductionLogController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("stock-report")]
        public async Task<IActionResult> GetDeductionLogs([FromQuery] DateFilter model, string restaurantId, string storeLocationId, string activity, string itemId)
        {
            var DeductionLogs = await _service.DeductionLogService.GetAllDeductionLogs(model, restaurantId, storeLocationId, activity, itemId);
            
            //var stock = await _service.ItemStoreLocationService.TakeStock(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, DeductionLogs.Data));
        }

        
    }
}

