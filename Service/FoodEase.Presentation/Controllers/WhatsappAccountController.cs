using Entities.DataTransferObjects;
using Entities.NonDbModels;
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
    public class WhatsappAccountController : ControllerBase
    {
        private readonly IServiceManager _service;

        public WhatsappAccountController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetWhatsappAccountsByRestaurant(string restaurantId, string revCenterId)
        {
            var WhatsappAccount = await _service.WhatsappAccountService.GetAllWhatsappAccountByRes(restaurantId, revCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, WhatsappAccount.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetWhatsappAccountById(string WhatsappAccountId)
        {
            var getResult = await _service.WhatsappAccountService.GetWhatsappAccount(WhatsappAccountId, false);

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
        
        [HttpPost("register")]
        public async Task<IActionResult> RegisterWhatsappAccount(AddWhatsappAccountDto model)
        {

            var addResult = await _service.WhatsappAccountService.AddWhatsappAccount(model, true);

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

        [HttpPost("save-details")]
        public async Task<IActionResult> SaveWhatsappAccountDetails(AddWhatsappAccountDto model)
        {
            var addResult = await _service.WhatsappAccountService.SaveDetails(model, true);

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
        [Authorize(Roles = "SoftwareDev") ]
        public async Task<IActionResult> ToggleWhatsappAccount(string WhatsappAccountId)
        {
            var updateResult = await _service.WhatsappAccountService.ToggleWhatsappAccount(WhatsappAccountId);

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
