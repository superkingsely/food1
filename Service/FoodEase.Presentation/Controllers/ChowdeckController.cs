using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.ChowDeck;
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
    public class ChowdeckController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ChowdeckController(IServiceManager service)
        {
            _service = service;
        }
        
        [HttpPost("get-delivery-fee")]
        public async Task<IActionResult> GetDeliveryFee(GetDeliveryFee model)
        {
            var addResult = await _service.ChowdeckService.GetDeliveryFee(model);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }
    }
}
