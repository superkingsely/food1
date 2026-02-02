using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class PromotionController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PromotionController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetPromotions()
        {
            var promotions = await _service.PromotionService.GetAllPromotions();

            return Ok(ResponseBuilder.BuildResponse(null, promotions.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPromotionById(string promotionId)
        {
            var getResult = await _service.PromotionService.GetPromotion(promotionId, false);

            if(getResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }
        
        [HttpPost("create-promotion")]
        public async Task<IActionResult> AddPromotion(AddPromotionDto model)
        {

            var addResult = await _service.PromotionService.AddPromotion(model, true);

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


        [HttpGet("validate")]
        public async Task<IActionResult> Validate(string promotionId)
        {
            var getResult = await _service.PromotionService.ValidatePromotion(promotionId, false);

            if(getResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }


        [HttpPut("update-promotion")]
        public async Task<IActionResult> UpdatePromotion(string promotionId, UpdatePromotionDto model)
        {
            var result = await _service.PromotionService.UpdatePromotion(promotionId, model);

            if(result.Status == ResponseStatus.Success)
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
        public async Task<IActionResult> TogglePromotion(string promotionId)
        {
            var updateResult = await _service.PromotionService.TogglePromotion(promotionId);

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
