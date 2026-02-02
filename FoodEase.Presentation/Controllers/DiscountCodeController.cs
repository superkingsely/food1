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
    public class DiscountCodeController : ControllerBase
    {
        private readonly IServiceManager _service;

        public DiscountCodeController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all")]
        public async Task<IActionResult> GetDiscountCodes()
        {
            var DiscountCodes = await _service.DiscountCodeService.GetAllDiscountCodes();

            return Ok(ResponseBuilder.BuildResponse(null, DiscountCodes.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetDiscountCodesByRestaurant([FromQuery]DateFilter model, string restaurantId)
        {
            var DiscountCodes = await _service.DiscountCodeService.GetAllDiscountCodesByRes(model, restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, DiscountCodes.Data));
        }

        [HttpGet("list-all-unexpired")]
        public async Task<IActionResult> GetUnexpiredDiscountCodes(string restaurantId)
        {
            var DiscountCodes = await _service.DiscountCodeService.GetAllUnExpired(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, DiscountCodes.Data));
        }

        [AllowAnonymous]
        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetDiscountCodeById(string discountCodeId)
        {
            var getResult = await _service.DiscountCodeService.GetDiscountCode(discountCodeId, false);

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

        [HttpPost("create-discountCode")]
        public async Task<IActionResult> AddDiscountCode(AddDiscountCodeDto model)
        {

            var addResult = await _service.DiscountCodeService.AddDiscountCode(model, true);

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
        [HttpGet("ValidateCode")]
        public async Task<IActionResult> ValidateCode(string discountCode, string restaurantId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(discountCode) || string.IsNullOrEmpty(restaurantId))
            {
                ModelState.AddModelError("Failed", "Discount Code or Restaurant Cannot Be Null Or Empty");
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }


            var validateCode = await _service.DiscountCodeService.CheckValidityByCode(discountCode, restaurantId, false);

           if (validateCode.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, validateCode.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", validateCode.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPost("edit-discount-code")]
        public async Task<IActionResult> EditDiscountCode([Required] string restaurantId, [Required] string code, EditDiscountCodeDto model)
        {

            var addResult = await _service.DiscountCodeService.EditDiscountCode(code, restaurantId, model, true);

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

        [HttpPatch("toggle")]
        public async Task<IActionResult> ToggleDiscountCode(string discountCodeId)
        {
            var updateResult = await _service.DiscountCodeService.ToggleDiscountCode(discountCodeId);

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
