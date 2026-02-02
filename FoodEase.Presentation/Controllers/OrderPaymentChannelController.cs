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
    public class OrderPaymentChannelController : ControllerBase
    {
        private readonly IServiceManager _service;

        public OrderPaymentChannelController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetOrderPaymentChannels()
        {
            var orderPaymentChannel = await _service.OrderPaymentChannelService.GetAllOrderPaymentChannel();

            return Ok(ResponseBuilder.BuildResponse(null, orderPaymentChannel.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetOrderPaymentChannelById(string orderPaymentChannelId)
        {
            var getResult = await _service.OrderPaymentChannelService.GetOrderPaymentChannel(orderPaymentChannelId, false);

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

        // [HttpPost("create-orderpaymentchannel")]
        // public async Task<IActionResult> AddOrderPaymentChannel(AddOrderPaymentChannelDto model)
        // {

        //     var addResult = await _service.OrderPaymentChannelService.AddOrderPaymentChannel(model, true);

        //     if (addResult.Status == ResponseStatus.Success)
        //     {
        //         return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
        //     }
        //     else
        //     {
        //         ModelState.AddModelError("Failed", addResult.Message);
        //         return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
        //     }
        // }

        [HttpPatch("toggle")]
        public async Task<IActionResult> ToggleOrderPaymentChannel(string orderPaymentChannelId)
        {
            var updateResult = await _service.OrderPaymentChannelService.ToggleOrderPaymentChannel(orderPaymentChannelId);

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
