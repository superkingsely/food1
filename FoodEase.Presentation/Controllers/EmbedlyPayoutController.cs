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
    public class EmbedlyPayoutController : ControllerBase
    {
        private readonly IServiceManager _service;

        public EmbedlyPayoutController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("Restaurant-Payout")]
        [Authorize(Roles = "SoftwareDev") ]
        public async Task<IActionResult> RestaurantPayout()
        {
            var getResult = await _service.EmbedlyPayoutService.ClientPayoutV3( true);

            if (getResult.Status  != ResponseStatus.Success)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }

      
    }
}
