using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Entities.NonDbModels;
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
    public class SynergyController : ControllerBase
    {
        private readonly IServiceManager _service;

        public SynergyController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPost("create-member")]
        [ProducesResponseType(typeof(GlobalResponse<SynergyMemberResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(CreateMemberDto model, CancellationToken token)
        {
            //var result = await _service.MosaicService.CreateMember(model, token); 
            //if (result.Status == ResponseStatus.Success)
            //{
            //    return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            //}
            //else
            //{
            //    ModelState.AddModelError("Failed", result.Message);
            //    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            //}

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.CreateMember(model, token));

        }

        [HttpPost("assign-order-to-member")]
        [ProducesResponseType(typeof(GlobalResponse<FoodeaseOrderBookingResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Assign([Required] string orderId, [Required] string memberId, [Required] string phoneNumber, CancellationToken token)
        {
            var result = await _service.OrderService.AssignToBooking(orderId, memberId, phoneNumber, token); 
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

        [HttpGet("get-by-phone")]
        [ProducesResponseType(typeof(GlobalResponse<SynergyMemberResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetMemberByPhone([Required] string phoneNumber, [Required] string organizationId, CancellationToken token)
        {
            // var result = await _service.MosaicService.GetMemberByPhone(phoneNumber, organizationId, token);
           
            // return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            
            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetMemberByPhone(phoneNumber, organizationId, token));
            
        }

        [HttpGet("get-member-orders")]
        public async Task<IActionResult> GetMemberOrder([FromQuery]DateFilter model, string restaurantId)
        {
            var getResult = await _service.OrderService.GetSynergyMemberOrders(model, restaurantId);
    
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

        [HttpGet("membership-tiers")]
        [ProducesResponseType(typeof(GlobalResponse<List<SynergyMembershipTierResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetMemberTiers([FromQuery] SynergyMembershipTierRequest model, CancellationToken token)
        {
            //var result = await _service.MosaicService.GetMemberbershipTiers(model, token);

            //return Ok(ResponseBuilder.BuildResponse(null, result.Data));

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetMemberbershipTiers(model, token));


        }

        [HttpGet("membership-groups")]
        [ProducesResponseType(typeof(GlobalResponse<List<SynergyMembershipGroupResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetMemberGroups([FromQuery] SynergyMembershipGroupRequest model, CancellationToken token)
        {
            //var result = await _service.MosaicService.GetMemberbershipGroups(model, token);
            
            //return Ok(ResponseBuilder.BuildResponse(null, result.Data));

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetMemberbershipGroups(model, token));

        }

        [HttpGet("membership-plans")]
        [ProducesResponseType(typeof(GlobalResponse<List<SynergyMembershipPlanResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetMemberPlans([FromQuery] SynergyMembershipPlanRequest model, CancellationToken token)
        {
            //var result = await _service.MosaicService.GetMemberbershipPlans(model, token);

            //return Ok(ResponseBuilder.BuildResponse(null, result.Data));

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetMemberbershipPlans(model, token));

        }

        [HttpGet("organizations")]
        [ProducesResponseType(typeof(GlobalResponse<List<MembershipBase>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetOrganizations([FromQuery] SynergyOrganizationRequest model, CancellationToken token)
        {
            // var result = await _service.MosaicService.GetOrganizations(model, token);
            
            // return Ok(ResponseBuilder.BuildResponse(null, result.Data));

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetOrganizations(model, token));

            
        }

        [HttpGet("locations")]
        [ProducesResponseType(typeof(GlobalResponse<List<SynergyLocationResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetLocations([FromQuery] SynergyLocationRequest model, CancellationToken token)
        {
            //var result = await _service.MosaicService.GetLocations(model, token);

            //return Ok(ResponseBuilder.BuildResponse(null, result.Data));

            return new ControllerResponse().ReturnResponse(await _service.MosaicService.GetLocations(model, token));

        }

    
    }
}
