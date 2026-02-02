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
    public class TransformationController : ControllerBase
    {
        private readonly IServiceManager _service;

        public TransformationController(IServiceManager service)
        {
            _service = service;
        }

    
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetTransformationsByRes([FromQuery] DateFilter model,string restaurantId)
        {
            var Transformation = await _service.TransformationService.GetAllTransformationsByRestaurant(model,restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, Transformation.Data));
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetTransformations()
        {
            var Transformation = await _service.TransformationService.GetAllTransformations();

            return Ok(ResponseBuilder.BuildResponse(null, Transformation.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetTransformationById(string TransformationId)
        {
            var getResult = await _service.TransformationService.GetTransformation(TransformationId, false);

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


        [HttpPost("create-transformation")]
        public async Task<IActionResult> AddTransformation(CreateTransformationDto model)
        {

            var addResult = await _service.TransformationService.AddTransformation(model, true);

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

        [HttpPut("update-transformation")]
        public async Task<IActionResult> UpdateTransformation(string transformationId, UpdateTransformationDto model)
        {
            var result = await _service.TransformationService.UpdateTransformation(transformationId, model);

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

        [HttpPut("approve-transformation")]
        public async Task<IActionResult> ApproveTransformation(string transformationId, string approvedById)
        {
            var checkForTransformation = await _service.TransformationService.GetTransformation(transformationId, true);

            if (checkForTransformation.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", checkForTransformation.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var result = await _service.TransformationService.AcceptTransformation(transformationId, approvedById);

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

        [HttpPut("reject-transformation")]
        public async Task<IActionResult> RejectTransformation(string transformationId, string rejectedById)
        {
            var result = await _service.TransformationService.RejectTransformation(transformationId, rejectedById);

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
        public async Task<IActionResult> ToggleTransformation(string TransformationId)
        {
            var updateResult = await _service.TransformationService.ToggleTransformation(TransformationId);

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
