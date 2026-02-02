using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Bond;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class BondController : ControllerBase
    {
        private readonly IServiceManager _service;

        public BondController(IServiceManager service)
        {
            _service = service;
        }
        
        
        // [HttpPost("create-merchant")]
        // [ProducesResponseType(typeof(GlobalResponse<CreateMerchantResponseDto>), StatusCodes.Status200OK)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        // public async Task<IActionResult> CreateMerchant(CreateMerchantDto model, CancellationToken token)
        // {

        //     return new ControllerResponse().ReturnResponse(await _service.BondService.CreateMerchant(model, token));

        // }

        [HttpPost("allocate-points")]
        [ProducesResponseType(typeof(GlobalResponse<CreateMerchantResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AllocatePoints(AllocatePointsDto model, CancellationToken token)
        {

            // var cust = await _service.BondService.GetCustomersByMerchant(model.MerchantId, model.Phone, token);

            // if (cust.Phone == null)
            // {
            //     ModelState.AddModelError("Not Found", $"Customer With Phone Number {model.Phone} Not Found");
            //     return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            //}

            var res = await _service.BondService.AllocatePoints(model, token);
            if (res.IsSuccess == false)
            {
                ModelState.AddModelError(res.ErrorMessage, res.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, res));
            }
            return Ok(ResponseBuilder.BuildResponse(null, res));

            //return new ControllerResponse().ReturnResponse(await _service.BondService.AllocatePoints(merchantId, model, token));

        }

        [HttpPost("create-customer")]
        public async Task<IActionResult> CreateCustomer(string merchantKey, CreateCustomerDto model, CancellationToken token)
        {

            var res = await _service.BondService.CreateCustomer(merchantKey, model, token);
            if (res  is null)
            {
                ModelState.AddModelError("Failed", "Failed to Create Customer");
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, "Failed to Create Customer"));
            }

            return Ok(ResponseBuilder.BuildResponse(null, res));

            //return new ControllerResponse().ReturnResponse(await _service.BondService.CreateCustomer(merchantKey, model, token));

        }

        // [HttpPost("allocate-points-to-customer")]
        // [ProducesResponseType(typeof(GlobalResponse<BondResponseDto>), StatusCodes.Status200OK)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        // [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        // public async Task<IActionResult> AllocatePointsToCustomer(AllocatePointsDto model, CancellationToken token)
        // {

        //     return new ControllerResponse().ReturnResponse(await _service.BondService.AllocatePoints(model, token));

        // }

        [HttpGet("get-customer")]
        [ProducesResponseType(typeof(GlobalResponse<GetCustomersResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetMerchantCustomer(string merchantId, string phone, CancellationToken token)
        {
            var res = await _service.BondService.GetCustomersByMerchant(merchantId, phone, token);
            if (res is null)
            {
                ModelState.AddModelError("Not Found", "Customer Not Found");
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, "Customer Not Found"));
            }

            //return new ControllerResponse().ReturnResponse(await _service.BondService.GetCustomersByMerchant(merchantId, token));
            return Ok(ResponseBuilder.BuildResponse(null, res));

        }
  

        [HttpGet("get-points-balance")]
        [ProducesResponseType(typeof(GlobalResponse<BondResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetPointsBalance(CancellationToken token)
        {
            return new ControllerResponse().ReturnResponse(await _service.BondService.GetCustomerPointsBalance(token));
            
        }

        

    
    }
}
