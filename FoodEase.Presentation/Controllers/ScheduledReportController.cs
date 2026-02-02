using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class ScheduledReportController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ScheduledReportController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPost("create-report")]
        [ProducesResponseType(typeof(GlobalResponse<GetScheduledReportDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddScheduledReport(AddScheduledReportDto model)
        {

            var addResult = await _service.ScheduledReportService.AddScheduledReport(model, true);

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

        [HttpGet("ReportFileFormats")]
        public async Task<IActionResult> ListAllFileFormats()
        {
            return Ok(ResponseBuilder.BuildResponse(null, await Task.Run(() => Enum.GetNames<ReportFileFormat>())));
        }

        [HttpGet("ReportFrequencyType")]
        public async Task<IActionResult> ListAllFrequencyType()
        {
            return Ok(ResponseBuilder.BuildResponse( null, await Task.Run(() => Enum.GetNames<FrequencyType>())));
        }

        [HttpGet("ReportTypes")]
        public async Task<IActionResult> ListAllReportTypes()
        {
            return Ok(ResponseBuilder.BuildResponse(null, await Task.Run(() => Enum.GetNames<ReportType>())));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetScheduledReportById(string scheduledReportId)
        {
            var getResult = await _service.ScheduledReportService.GetScheduledReport(scheduledReportId, false);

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

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetScheduledReportByRestaurant([FromQuery] DateFilter model, string restaurantId)
        {
            var centers = await _service.ScheduledReportService.GetAllScheduledReports(model, restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateReport(string scheduledReportId)
        {
            var result = await _service.ScheduledReportService.Update(scheduledReportId);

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

        [HttpPut("update-report")]
        public async Task<IActionResult> UpdateScheduledReport(string scheduledReportId, UpdateScheduledReportDto model)
        {
            var result = await _service.ScheduledReportService.UpdateScheduledReport(scheduledReportId, model);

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

        [HttpDelete("remove-report")]
        public async Task<IActionResult> RemoveScheduledReport(string scheduledReportId)
        {
            var deleteResult = await _service.ScheduledReportService.Delete(scheduledReportId);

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

        [HttpPost("TestReportView")]
        [Authorize(Roles="SoftwareDev")]
        public async Task<IActionResult> TestReport(string scheduledReportManagerId)
        {
            await _service.ScheduledReportService.ReportGeneratorByManager(scheduledReportManagerId, false);
            return Ok();
        }

        
    }
}
