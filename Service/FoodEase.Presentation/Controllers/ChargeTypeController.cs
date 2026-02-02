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
    public class ChargeTypeController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ChargeTypeController(IServiceManager service)
        {
            _service = service;
        }
        

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetChargeTypes()
        {
            var chargeTypes = await _service.ChargeTypeService.GetAllChargeTypes();

            return Ok(ResponseBuilder.BuildResponse(null, chargeTypes.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetChargeTypesByRestaurant(string restaurantId)
        {
            var ChargeTypes = await _service.ChargeTypeService.GetAllChargeTypeByRestaurant(restaurantId, false);
        

            return Ok(ResponseBuilder.BuildResponse(null, ChargeTypes));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetChargeTypeById(string chargeTypeId)
        {
            var getResult = await _service.ChargeTypeService.GetChargeType(chargeTypeId, false);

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

        [HttpPost("create-chargetype")]
        public async Task<IActionResult> AddchargeType(AddChargeTypeDto model)
        {

            var addResult = await _service.ChargeTypeService.AddChargeType(model, true);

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

        [HttpPut("update-chargetype")]
        public async Task<IActionResult> UpdatechargeType(string orderChargeId, UpdateChargeTypeDto model)
        {
            var result = await _service.ChargeTypeService.UpdateChargeType(orderChargeId, model);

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

        [HttpPut("toggle-chargetype")]
        public async Task<IActionResult> TogglechargeType(string orderChargeId)
        {
            var result = await _service.ChargeTypeService.ToggleChargeType(orderChargeId);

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


        [HttpDelete("remove-chargetype")]
        public async Task<IActionResult> RemovechargeType(string chargeTypeId)
        {
            var deleteResult = await _service.ChargeTypeService.RemoveChargeType(chargeTypeId);

            if (deleteResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", deleteResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, deleteResult.Message));
            }
        }
    }
}
