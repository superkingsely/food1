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
    public class ShiftListController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ShiftListController(IServiceManager service)
        {
            _service = service;
        }


        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetShiftLists(string restaurantId)
        {
            var shiftList = await _service.ShiftListService.GetAllShiftList(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, shiftList.Data));
        }

        [HttpGet("list-all-active")]
        public async Task<IActionResult> GetAllActive(string restaurantId)
        {
            var shiftList = await _service.ShiftListService.GetAllActive(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, shiftList.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetShiftListById(string shiftListId)
        {
            var getResult = await _service.ShiftListService.GetShiftList(shiftListId, false);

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

        [HttpPost("create-shift-list")]
        public async Task<IActionResult> AddShiftList(AddShiftListDto model)
        {

            var addResult = await _service.ShiftListService.AddShiftList(model, true);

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

        [HttpPut("update-shift-list")]
        public async Task<IActionResult> UpdateShiftList(string shiftListId, UpdateShiftListDto model)
        {
            var result = await _service.ShiftListService.UpdateShiftList(shiftListId, model);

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
        public async Task<IActionResult> ToggleShiftList(string shiftListId)
        {
            var updateResult = await _service.ShiftListService.ToggleShiftList(shiftListId);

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
