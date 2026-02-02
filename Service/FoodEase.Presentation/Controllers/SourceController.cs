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
    public class SourceController : ControllerBase
    {
        private readonly IServiceManager _service;

        public SourceController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetSources()
        {
            var Source = await _service.SourceService.GetAllSources();

            return Ok(ResponseBuilder.BuildResponse(null, Source.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetSourceById(string sourceId)
        {
            var getResult = await _service.SourceService.GetSource(sourceId, false);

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

        [HttpPost("create-source")]
        public async Task<IActionResult> AddSource(AddSourceDto model)
        {

            var addResult = await _service.SourceService.AddSource(model, true);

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

        [HttpPut("update-source")]
        public async Task<IActionResult> UpdateSource(string sourceId, UpdateSourceDto model)
        {
            var result = await _service.SourceService.UpdateSource(sourceId, model);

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
        public async Task<IActionResult> ToggleSource(string sourceId)
        {
            var updateResult = await _service.SourceService.ToggleSource(sourceId);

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
