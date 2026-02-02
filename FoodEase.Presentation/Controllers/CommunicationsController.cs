using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [AllowAnonymous]

    public class CommunicationsController : ControllerBase
    {
        private readonly IServiceManager _service;

        public CommunicationsController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPost("send-contact-email")]
        public async Task<IActionResult> SendContactEmail(ContactMessageDto model, CancellationToken token)
        {

            var emailDto = await _service.CommunicationService.SendContactMessage(model, token);

            if (emailDto.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", emailDto.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var commsResult = await _service.CommsService.SendEmail(emailDto.Data);

            if (commsResult)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Contact message sent successfully"));
            }
            else
            {
                ModelState.AddModelError("Failed", "Unable to send message");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPost("send-contact-form")]
        public async Task<IActionResult> ContactForm(ContactFormDto model, CancellationToken token)
        {
            var emailDto = await _service.CommunicationService.SendContactEmail(model, token);

            if (emailDto.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", emailDto.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var commsResult = await _service.CommsService.SendEmail(emailDto.Data);

            if (commsResult)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Contact message sent successfully"));
            }
            else
            {
                ModelState.AddModelError("Failed", "Unable to send message");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPost("send-whatsapp-message")]
        public async Task<IActionResult> WhatsappMessage(string businessId, SendWhatsappMessage model, CancellationToken token)
        {
            var emailDto = await _service.WhatsappService.SendMessage(businessId, model);

            if (emailDto == false)
            {
                ModelState.AddModelError("Failed", "Failed");
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, emailDto));
        }
        
        [HttpPost("fetch-templates")]
        public async Task<IActionResult> FetchTemplates(string businessId, CancellationToken token)
        {
            var result = await _service.WhatsappService.FetchTemplates(businessId);

            if (result.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            return Ok(ResponseBuilder.BuildResponse(null, result.Data));
        }

    }
}
