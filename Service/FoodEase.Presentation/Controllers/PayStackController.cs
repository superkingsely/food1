using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using Entities.DataTransferObjects.Integrations.PayStack;
using Entities.NonDbModels;
using Hangfire;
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
    public class PayStackController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PayStackController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPost("Webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook(WebhookDto model, CancellationToken token)
        {
            var transaction = await _service.PaymentService.TransactionWebhook(model, token);

            if (transaction is false)
            {
                return BadRequest();
            }


            return Ok();
        }

        [HttpPost("Assign-Webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> AssignWebhook(AssignWebhook model, CancellationToken token)
        {
            var transaction = await _service.PaymentService.AssignWebhook(model, token);

            if (transaction is null)
            {
                return BadRequest();
            }

            return Ok();
        }

        [HttpPost("Nomba-Webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> NombaWebhook(NombaWebHookDto model, CancellationToken token)
        {
            // var transaction = await _service.PaymentService.NombaTransactionWebhook(model, token);

            // if (transaction is false)
            // {
            //     return BadRequest();
            // }

            // var order = await _service.OrderService.WebOrderPayment(orderId);
            // if (order.Status != ResponseStatus.Success)
            // {
            //     return BadRequest();
            // }


                return Ok();
        }

        [HttpPost("Whatsapp-Webhook")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(GlobalResponse<NombaWebHookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> WhatsappWebhook(NombaWebHookDto model, CancellationToken token)
        {

            if (model.data == null)
            {
                return UnprocessableEntity();
            }

            var transaction = await _service.PaymentService.WhatsappTransactionWebhook(model, token);

            if (transaction is null)
            {
                return UnprocessableEntity(transaction);
            }



            return Ok();
        }

        [HttpPost("Embedly-Webhook")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(GlobalResponse<EmbedlyWebhookDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> EmbedlyWebhook(EmbedlyWebhookDto model, CancellationToken token)
        {

            if (model.Data == null)
            {
                return UnprocessableEntity();
            }

            var transaction = await _service.PaymentService.EmbedlyWebhook(model, token);

            if (transaction is null)
            {
                return UnprocessableEntity(transaction);
            }



            return Ok();
        }

        [HttpPost("Flw-Webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> FlwWebhook(FlwWebhookRequest model, CancellationToken token)
        {
            var transaction = await _service.PaymentService.FlwWebhook(model, token);

            if (transaction is false)
            {
                return BadRequest();
            }

            // var order = await _service.OrderService.WebOrderPayment(orderId);
            // if (order.Status != ResponseStatus.Success)
            // {
            //     return BadRequest();
            // }


            return Ok();
        }


        [HttpPost("assign-virtual-account")]
        [AllowAnonymous]
        public async Task<IActionResult> AssignVirtualAccount(string restaurantId, AssignDVA model, CancellationToken token)
        {
            var transaction = await _service.PaymentService.AssignDVA(restaurantId, model, token);

            if (transaction.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", transaction.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, transaction.Message));
            }

        }
        
        [HttpPost("Wema-Webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> WemaWebhook(WebhookDto model, CancellationToken token)
        {
            // var transaction = await _service.PaymentService.NombaTransactionWebhook(model, token);

            // if (transaction is false)
            // {
            //     return BadRequest();
            // }

            // var order = await _service.OrderService.WebOrderPayment(orderId);
            // if (order.Status != ResponseStatus.Success)
            // {
            //     return BadRequest();
            // }


                return Ok();
        }

        

        // [HttpGet("get-sub-accounts")]
        // [AllowAnonymous]
        // public async Task<IActionResult> GetSubAccounts(CancellationToken token)
        // {
        //     var res = await _service.NombaService.GetNombaSubAccounts(token);
        //     if (res is null)
        //     {
        //         ModelState.AddModelError("Not Found", "Failed");
        //         return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, "Customer Not Found"));
        //     }

        //     //return new ControllerResponse().ReturnResponse(await _service.BondService.GetCustomersByMerchant(merchantId, token));
        //     return Ok(ResponseBuilder.BuildResponse(null, res));
        //    // return new ControllerResponse().ReturnResponse(await _service.NombaService.GetNombaSubAccounts(token));
            
        // }
    }
}
