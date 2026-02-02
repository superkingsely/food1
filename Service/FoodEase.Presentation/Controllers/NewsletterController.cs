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
    public class NewsletterController : ControllerBase
    {
        private readonly IServiceManager _service;

        public NewsletterController(IServiceManager service)
        {
            _service = service;
        }


        [AllowAnonymous]
        [HttpGet("list-all")]
        public async Task<IActionResult> GetNewsletteres(string restaurantId)
        {
            var newsletter = await _service.NewsletterService.GetAllNewsletter(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, newsletter.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetNewsletterById(string newsletterId)
        {
            var getResult = await _service.NewsletterService.GetNewsletter(newsletterId, false);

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

        [HttpPost("create-newsletter")]
        public async Task<IActionResult> AddNewsletter(AddNewsletterDto model)
        {

            var addResult = await _service.NewsletterService.AddNewsletter(model, true);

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

        [HttpPut("update-newsletter")]
        public async Task<IActionResult> UpdateNewsletter(string newsletterId, UpdateNewsletterDto model)
        {
            var result = await _service.NewsletterService.UpdateNewsletter(newsletterId, model);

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

        [AllowAnonymous]
        [HttpPut("add-email")]
        public async Task<IActionResult> AddEmail(string newsletterId, UpdateNewsletterDto model)
        {
            var result = await _service.NewsletterService.AddEmail(newsletterId, model);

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
        public async Task<IActionResult> ToggleNewsletter(string newsletterId)
        {
            var updateResult = await _service.NewsletterService.ToggleNewsletter(newsletterId);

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
