using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly IServiceManager _service;

        public SessionController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetSessions()
        {
            var Sessions = await _service.SessionService.GetAllSessions();

            return Ok(ResponseBuilder.BuildResponse(null, Sessions.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetSessionsByRestaurant([FromQuery] DateFilter model, string restaurantId, string revCenterId, string status)
        {
            var Sessions = await _service.SessionService.GetAllSessionsByRestaurant(model, restaurantId, revCenterId, status, false);

            return Ok(ResponseBuilder.BuildResponse(null, Sessions.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetSessionById(string sessionId)
        {
            var getResult = await _service.SessionService.GetSession(sessionId, false);

            if(getResult.Status == ResponseStatus.NotFound)
            {
                ModelState.AddModelError("Notfound", getResult.Message);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                var resolve = await _service.SessionService.ResolveSession(sessionId, getResult.Data.RestaurantId, true);
                return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
            }
        }

        [HttpPost("create-Session")]
        public async Task<IActionResult> AddSession(AddSessionDto model)
        {

            var addResult = await _service.SessionService.AddSession(model, true);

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

        [HttpPatch("close-session")]
        //[Authorize(Roles = "Supervisor,Admin,Manager,Cashier,SoftwareDev")]
        public async Task<IActionResult> CloseSession(CloseSessionDto model)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var updateResult = await _service.SessionService.SessionUpdate(model, loggedInUser, SessionStatus.Closed.ToString(), true);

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

        [HttpPatch("resolve")]
        //[Authorize(Roles = "Supervisor,Admin,Manager")]
        public async Task<IActionResult> ResolveSession(string restaurantId, string sessionId)
        {
            //var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var updateResult = await _service.SessionService.ResolveSession(sessionId, restaurantId, true);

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

        [HttpPost("initiate-resolve-session-job")]
        [ProducesResponseType(typeof(GlobalResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PastAppointmentsCron(string restaurantId, string sessionId)
        {
            await _service.SessionService.InitiateResolveSessionJob(sessionId, restaurantId); 

            return Ok(ResponseBuilder.BuildResponse(null, "Done"));
        }

        [HttpPost("stop-resolve-session-job")]
        [ProducesResponseType(typeof(GlobalResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> StopPastAppointmentsCron()
        {
            await _service.SessionService.StopJobForResolveSession(); 

            return Ok(ResponseBuilder.BuildResponse(null, "Done"));
        }




        // [HttpPatch("toggle")]
        // public async Task<IActionResult> ToggleSession(string SessionId)
        // {
        //     var updateResult = await _service.SessionService.ToggleSession(SessionId);

        //     if (updateResult.Status != ResponseStatus.Success)
        //     {
        //         ModelState.AddModelError("Failed", updateResult.Message);
        //         return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
        //     }
        //     else
        //     {
        //         return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data));
        //     }
        // }
    }
}
