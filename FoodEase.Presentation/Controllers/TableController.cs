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
    public class TableController : ControllerBase
    {
        private readonly IServiceManager _service;

        public TableController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetTables()
        {
            var tables = await _service.TableService.GetAllTables();

            return Ok(ResponseBuilder.BuildResponse(null, tables.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-inactive-tables")]
        public async Task<IActionResult> GetActiveTables(string revenueCenterId)
        {
            var tables = await _service.TableService.GetAllInActiveTables(revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, tables.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetTablesByRestaurant(string  restaurantId)
        {
            var tables = await _service.TableService.GetAllTablesByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, tables.Data));
        }

        [HttpGet("list-all-by-revenuecenter")]
        public async Task<IActionResult> GetTablesByRevenueCenter(string revenueCenterId)
        {
            var tables = await _service.TableService.GetAllTablesByRevenueCenter(revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, tables.Data));
        }

        [HttpGet("get-by-number")]
        public async Task<IActionResult> GetTableByNumber(int tableNumber, string revenueCenterId)
        {
            var getResult = await _service.TableService.GetTableByNumber(revenueCenterId,tableNumber, false);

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


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetTableById(string tableId)
        {
            var getResult = await _service.TableService.GetTable(tableId, false);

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

        [HttpPost("create-table")]
        public async Task<IActionResult> AddTable(AddTableDto model)
        {

            var addResult = await _service.TableService.AddTable(model, true);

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

        [HttpPost("create-multiple-tables")]
        public async Task<IActionResult> AddMultipleTable(AddMultipleTableDto model, int number)
        {

            var addResult = await _service.TableService.AddMultipleTables(model, number, true);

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

        [HttpPatch("deactivate-table")]
        public async Task<IActionResult> ActivateTable(string tableId)
        {
            var updateResult = await _service.TableService.DeactivateTable(tableId);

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


        [HttpPut("update-table")]
        public async Task<IActionResult> UpdateTable(string tableId, UpdateTableDto model)
        {
            var result = await _service.TableService.UpdateTable(tableId, model);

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
        public async Task<IActionResult> ToggleTable(string tableId)
        {
            var updateResult = await _service.TableService.ToggleTable(tableId);

            if (updateResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", updateResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data.IsActive));
            }
        }
    }
}
