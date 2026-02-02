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
    public class TaxController : ControllerBase
    {
        private readonly IServiceManager _service;

        public TaxController(IServiceManager service)
        {
            _service = service;
        }


        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetTaxes(string restaurantId)
        {
            var tax = await _service.TaxService.GetAllTax(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, tax.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetTaxById(string taxId)
        {
            var getResult = await _service.TaxService.GetTax(taxId, false);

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

        [HttpPost("create-Tax")]
        public async Task<IActionResult> AddTax(AddTaxDto model)
        {

            var addResult = await _service.TaxService.AddTax(model, true);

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

        [HttpPut("update-Tax")]
        public async Task<IActionResult> UpdateTax(string taxId, UpdateTaxDto model)
        {
            var result = await _service.TaxService.UpdateTax(taxId, model);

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
        public async Task<IActionResult> ToggleTax(string taxId)
        {
            var updateResult = await _service.TaxService.ToggleTax(taxId);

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
