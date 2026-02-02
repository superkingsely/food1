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
    public class InventoryShiftController : ControllerBase
    {
        private readonly IServiceManager _service;

        public InventoryShiftController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all-shift-reports")]
        public async Task<IActionResult> GetInventoryShifts([Required] [FromQuery] ShiftFilter model, [Required] string restaurantId, [Required] string revenueCenterId)
        {
            var inventoryShift = await _service.InventoryShiftService.GetAllShiftReports(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, inventoryShift.Data));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetInventoryShift(string shiftReportId)
        {
            var inventoryShift = await _service.InventoryShiftService.GetShiftReport(shiftReportId, false);

            return Ok(ResponseBuilder.BuildResponse(null, inventoryShift.Data));
        }

        [AllowAnonymous]
        [HttpGet("check-uom")]
        public async Task<IActionResult> CheckUOM(string restaurantId, string revCenterId)
        {
            var inventoryShift = await _service.InventoryShiftService.CheckUOM(restaurantId, revCenterId, true);

            return Ok(ResponseBuilder.BuildResponse(null, inventoryShift.Data));
        }

        [HttpGet("inventory-shift-report")]
        public async Task<IActionResult> InventoryShiftReport([Required] [FromQuery]GenShiftFilter model,[Required] string restaurantId,[Required] string revenueCenterId, string staffId)
        {
            var inventoryShift = await _service.InventoryShiftService.NewShiftReport(model, restaurantId, revenueCenterId, staffId, true);
            
            if (inventoryShift.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, inventoryShift.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", inventoryShift.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            // return Ok(ResponseBuilder.BuildResponse(null, inventoryShift.Data));
        }


        [HttpPut("update-shift-report")]
        public async Task<IActionResult> UpdateInventoryShift(string shiftReportId, List<UpdateInventoryShiftDto> model)
        {
            var result = await _service.InventoryShiftService.UpdateShiftReport(shiftReportId, model);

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

        [HttpPut("add-item")]
        public async Task<IActionResult> AddItem(string shiftReportId, List<AddInventoryShiftDto> model)
        {
            var result = await _service.InventoryShiftService.AddItemToReport(shiftReportId, model);

            if (result.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPut("approve-shift-report")]
        public async Task<IActionResult> ApproveInventoryShift(ApproveShiftReportDto model)
        {
            var result = await _service.InventoryShiftService.ApproveShiftReport(model);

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

        [HttpPut("reject-shift-report")]
        public async Task<IActionResult> RejectInventoryShift(RejectShiftReportDto model)
        {
            var result = await _service.InventoryShiftService.RejectShiftReport(model);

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

        [HttpPut("draft-shift-report")]
        public async Task<IActionResult> DraftInventoryShift(string shiftReportId, List<AddInventoryShiftDto> model)
        {
            var result = await _service.InventoryShiftService.DraftShiftReport(shiftReportId, model);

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

