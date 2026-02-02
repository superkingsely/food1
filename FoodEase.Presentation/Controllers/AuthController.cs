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

    public class AuthController : ControllerBase
    {
        private readonly IServiceManager _service;

        public AuthController(IServiceManager service)
        {
            _service = service;
        }

        [HttpPost("admin-login")]
        public async Task<IActionResult> Login(AdminLoginRequest model)
        {
            var response = await _service.UserService.Login(model);

            if (response.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", response.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

        }

        [HttpPost("staff-login")]
        public async Task<IActionResult> StaffLogin(LoginRequestModel model)
        {
            var response = await _service.UserService.StaffLogin(model);

            if (response.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", response.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

        }

        [HttpPost("no-session-login")]
        public async Task<IActionResult> NoSessionLogin(LoginRequestModel model)
        {
            var response = await _service.UserService.NoSessionLogin(model);

            if (response.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", response.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

        }
        
        [AllowAnonymous]
        [HttpPost("customer-login")]
        public async Task<IActionResult> CustomerLogin(CustomerLoginRequest model)
        {
            var response = await _service.UserService.CustomerLogin(model);

            if (response.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", response.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

        }

        [HttpPost("generate-refresh-token")]
        public async Task<IActionResult> RefreshUserToken(GenerateRefreshTokenDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            var result = await _service.UserService.RefreshUserToken(model, false);

            return Ok(ResponseBuilder.BuildResponse(null, result));
        }

        [HttpPost("generate-bearer-token")]
        //[Authorize(Roles = "SoftwareDev")]
        public async Task<IActionResult> RefreshBearerToken(RequestBearerTokenModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                try
                {
                    var result = await _service.UserService.ApiToken(model.UserId, false);

                    if (result is null)
                        return BadRequest();

                    return Ok(result);
                }
                catch (System.Exception ex)
                {
                    return BadRequest(ex.Message + " " + ex.InnerException?.Message);
                }
            }
        }

        [HttpPost("revoke-user-token")]
        public async Task<IActionResult> RevoteUserToken(string userId)
        {
            var revokeResult = await _service.UserService.RevokeUserToken(userId);

            if (revokeResult.Status != ResponseStatus.Success )
            {
                ModelState.AddModelError("Error", "Failed to revoke user token");
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));
                
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, "User Token revoked successfully"));
            }
        }

        [HttpPost("verify-pin")]
        public async Task<IActionResult> VerifyPin(string userId, string pin)
        {
            var response = await _service.UserService.VerifyPin(userId, pin);

            if (response.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", response.Message);
                return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }


        }

        [HttpPost("reset-staff-pin")]
        public async Task<IActionResult> ResetStaffPin(ResetPin model, string idNumber)
        {
            var resetPin = await _service.UserService.ChangePin(idNumber, model);

            if (resetPin.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", resetPin.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Pin Reset Successfully"));
            }

        }

        [HttpPost("change-staff-pin")]
        public async Task<IActionResult> ChangeStaffPin(ChangePin model, string idNumber)
        {
            var resetPin = await _service.UserService.ResetPin(idNumber, model);

            if (resetPin.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", resetPin.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Pin Reset Successfully"));
            }

        }

        [HttpPost("change-admin-password")]
        public async Task<IActionResult> ChangeAdminPassword(ChangePassword model, string staffId)
        {
            var resetPin = await _service.UserService.ChangePassword(staffId, model);

            if (resetPin.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", resetPin.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Password Changed Successfully"));
            }

        }

        [HttpPost("reset-admin-password")]
        public async Task<IActionResult> ResetAdminPassword(ResetPassword model, string staffId)
        {
            var resetPin = await _service.UserService.ResetPassword(staffId, model);

            if (resetPin.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", resetPin.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, "Password Changed Successfully"));
            }

        }

    }
}

