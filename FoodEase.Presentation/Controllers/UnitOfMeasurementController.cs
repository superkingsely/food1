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
    public class UnitOfMeasurementController : ControllerBase
    {
        private readonly IServiceManager _service;

        public UnitOfMeasurementController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetUnitOfMeasurements()
        {
            var UnitOfMeasurement = await _service.UnitOfMeasurementService.GetAllUnitOfMeasurement();

            return Ok(ResponseBuilder.BuildResponse(null, UnitOfMeasurement.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetUnitOfMeasurementByRestaurant(string restaurantId)
        {
            var unitOfMeasurement = await _service.UnitOfMeasurementService.GetAllUnitOfMeasurementByRes(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, unitOfMeasurement.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetUnitOfMeasurementById(string unitOfMeasurementId)
        {
            var getResult = await _service.UnitOfMeasurementService.GetUnitOfMeasurement(unitOfMeasurementId, false);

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

        [AllowAnonymous]
        [HttpPost("create-UnitOfMeasurement")]
        public async Task<IActionResult> AddUnitOfMeasurement(AddUnitOfMeasurementDto model)
        {

            var addResult = await _service.UnitOfMeasurementService.AddUnitOfMeasurement(model, true);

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

        [AllowAnonymous]
        [HttpPost("create-multi")]
        public async Task<IActionResult> AddMultu(string restaurantId)
        {

            var addResult = await _service.UnitOfMeasurementService.AddMulti(restaurantId, true);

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

        [HttpPut("update-UnitOfMeasurement")]
        public async Task<IActionResult> UpdateUnitOfMeasurement(string unitOfMeasurementId, UpdateUnitOfMeasurementDto model)
        {
            var result = await _service.UnitOfMeasurementService.UpdateUnitOfMeasurement(unitOfMeasurementId, model);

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
        public async Task<IActionResult> ToggleUnitOfMeasurement(string unitOfMeasurementId)
        {
            var updateResult = await _service.UnitOfMeasurementService.ToggleUnitOfMeasurement(unitOfMeasurementId);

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
