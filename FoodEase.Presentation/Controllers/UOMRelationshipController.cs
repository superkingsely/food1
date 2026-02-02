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
    public class UnitOfMeasurementRelationshipController : ControllerBase
    {
        private readonly IServiceManager _service;

        public UnitOfMeasurementRelationshipController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all")]
        public async Task<IActionResult> GetUnitOfMeasurementRelationships()
        {
            var unitOfMeasurementRelationship = await _service.UnitOfMeasurementRelationshipService.GetAllUnitOfMeasurementRelationship();

            return Ok(ResponseBuilder.BuildResponse(null, unitOfMeasurementRelationship.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetUnitOfMeasurementRelationshipsByRestaurant(string restaurantId)
        {
            var unitOfMeasurementRelationship = await _service.UnitOfMeasurementRelationshipService.GetAllUnitOfMeasurementRelationshipByRes(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, unitOfMeasurementRelationship.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetUnitOfMeasurementRelationshipById(string unitOfMeasurementRelationshipId)
        {
            var getResult = await _service.UnitOfMeasurementRelationshipService.GetUnitOfMeasurementRelationship(unitOfMeasurementRelationshipId, false);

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

        [HttpPost("create-UnitOfMeasurementRelationship")]
        public async Task<IActionResult> AddUnitOfMeasurementRelationship(CreateUOMRelationshipDto model)
        {

            var addResult = await _service.UnitOfMeasurementRelationshipService.AddUnitOfMeasurementRelationship(model, true);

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

        [HttpPut("update-UnitOfMeasurementRelationship")]
        public async Task<IActionResult> UpdateUnitOfMeasurementRelationship(string unitOfMeasurementRelationshipId, UpdateUOMRelationshipDto model)
        {
            var result = await _service.UnitOfMeasurementRelationshipService.UpdateUnitOfMeasurementRelationship(unitOfMeasurementRelationshipId, model);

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
        public async Task<IActionResult> ToggleUnitOfMeasurementRelationship(string UnitOfMeasurementRelationshipId)
        {
            var updateResult = await _service.UnitOfMeasurementRelationshipService.ToggleUnitOfMeasurementRelationship(UnitOfMeasurementRelationshipId);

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
