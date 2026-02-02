using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class StockTakeController : ControllerBase
    {
        private readonly IServiceManager _service;

        public StockTakeController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetStockTakesByRes([FromQuery] DateFilter model,string restaurantId)
        {
            var StockTake = await _service.StockTakeService.GetAllStockTakesByRestaurant(model,restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, StockTake.Data));
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetStockTakes()
        {
            var StockTake = await _service.StockTakeService.GetAllStockTakes();

            return Ok(ResponseBuilder.BuildResponse(null, StockTake.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetStockTakeById(string StockTakeId)
        {
            var getResult = await _service.StockTakeService.GetStockTake(StockTakeId, false);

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


        [HttpPost("create-stock-take")]
        public async Task<IActionResult> AddStockTake(AddStockTakeDto model)
        {

            var addResult = await _service.StockTakeService.AddStockTake(model, true);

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

        [HttpPatch("create-stock-adjustment")]
        public async Task<IActionResult> AddStockAdjustment(StockAdjustmentDto model)
        {

            var addResult = await _service.StockTakeService.StockAdjustment(model);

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

        [HttpPut("update-stock-take")]
        public async Task<IActionResult> UpdateStockTake(string StockTakeId, UpdateStockTakeDto model)
        {
            var result = await _service.StockTakeService.UpdateStockTake(StockTakeId, model);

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

        [HttpPut("approve-stock-take")]
        public async Task<IActionResult> ApproveStockTake(string stockTakeId, string approvedById)
        {
            var checkForStockTake = await _service.StockTakeService.GetStockTake(stockTakeId, true);

            if (checkForStockTake.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForStockTake.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var result = await _service.StockTakeService.AcceptStockTake(stockTakeId, approvedById);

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

        [HttpPut("reject-stock-take")]
        public async Task<IActionResult> RejectStockTake(string stockTakeId, string rejectedById)
        {
            var result = await _service.StockTakeService.VoidStockTake(stockTakeId, rejectedById);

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

        [HttpPut("draft-stock-take")]
        public async Task<IActionResult> DraftStockTake(string stockTakeId)
        {
            var result = await _service.StockTakeService.DraftStockTake(stockTakeId);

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
        public async Task<IActionResult> ToggleStockTake(string StockTakeId)
        {
            var updateResult = await _service.StockTakeService.ToggleStockTake(StockTakeId);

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
