using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class FoodCostController : ControllerBase
    {
        private readonly IServiceManager _service;

        public FoodCostController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all-food-costs")]
        public async Task<IActionResult> GetFoodCosts([Required] [FromQuery] DateFilter model, [Required] string restaurantId, string revenueCenterId)
        {
            var FoodCost = await _service.FoodCostService.GetAllFoodCosts(model, restaurantId, revenueCenterId);

            if (FoodCost.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, FoodCost.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", FoodCost.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpGet("food-cost-report")]
        public async Task<IActionResult> FoodCostReport([Required] [FromQuery]DateFilter model,[Required] string restaurantId, [Required] string revenueCenterId)
        {
            var FoodCost = await _service.FoodCostService.FoodCostReport(model, restaurantId, revenueCenterId, true);
            
            if (FoodCost.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, FoodCost.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", FoodCost.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            // return Ok(ResponseBuilder.BuildResponse(null, FoodCost.Data));
        }

        [HttpGet("total-food-cost-report")]
        public async Task<IActionResult> TotalFoodCostReport([Required] [FromQuery]DateFilter model,[Required] string restaurantId)
        {
            var FoodCost = await _service.FoodCostService.TotalFoodCostReport(model, restaurantId,  true);
            
            if (FoodCost.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, FoodCost.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", FoodCost.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            // return Ok(ResponseBuilder.BuildResponse(null, FoodCost.Data));
        }

        [HttpPut("update-food-cost")]
        public async Task<IActionResult> UpdateFoodCost(string foodCostId, List<UpdateFoodCostDto> model)
        {
            var result = await _service.FoodCostService.UpdateFoodCost(foodCostId, model);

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

    }
}

