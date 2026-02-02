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
    public class NombaAccountController : ControllerBase
    {
        private readonly IServiceManager _service;

        public NombaAccountController(IServiceManager service)
        {
            _service = service;
        }

        // [HttpGet("list-all")]
        // public async Task<IActionResult> GetNombaAccount()
        // {
        //     var NombaAccount = await _service.NombaAccountService.GetAllNombaAccount();

        //     return Ok(ResponseBuilder.BuildResponse(null, NombaAccount.Data));
        // }


        [HttpGet("list-all-by-restaurant")]
        [Authorize(Roles = "SoftwareDev")  ]
        public async Task<IActionResult> GetNombaAccountsByRestaurant(string restaurantId, string revCenterId)
        {
            var NombaAccount = await _service.NombaAccountService.GetAllNombaAccountByRes(restaurantId, revCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, NombaAccount.Data));
        }

        [HttpGet("get-subaccounts")]
        //[Authorize(Roles = "SoftwareDev")  ]
        public async Task<IActionResult> GetSubAccounts(string accountId)
        {
            var NombaAccount = await _service.NombaService.GetSubAccounts(accountId);

            return Ok(ResponseBuilder.BuildResponse(null, NombaAccount.Data));
        }


        [HttpGet("get-by-id")]
        [Authorize(Roles = "SoftwareDev")  ]
        public async Task<IActionResult> GetNombaAccountById(string nombaAccountId)
        {
            var getResult = await _service.NombaAccountService.GetNombaAccount(nombaAccountId, false);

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

        [Authorize(Roles = "SoftwareDev")  ]
        [HttpPost("create-NombaAccount")]
        public async Task<IActionResult> AddNombaAccount(AddNombaAccountDto model)
        {

            var addResult = await _service.NombaAccountService.AddNombaAccount(model, true);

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

        [AllowAnonymous]
        [HttpPost("add-rev")]
        public async Task<IActionResult> AddRev(NombaRevDto model)
        {

            var addResult = await _service.NombaAccountService.AddRev(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("add-flw-rev")]
        public async Task<IActionResult> AddFlwRev(NombaRevDto model)
        {

            var addResult = await _service.NombaAccountService.AddFlwRev(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("add-paystack-rev")]
        public async Task<IActionResult> AddPaystackRev(NombaRevDto model)
        {

            var addResult = await _service.NombaAccountService.AddPaystackRev(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("add-embedly-rev")]
        public async Task<IActionResult> AddEmbedlyRev(NombaRevDto model)
        {

            var addResult = await _service.NombaAccountService.AddEmbedlyRev(model, true);
            if (addResult.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

       


        [HttpPatch("toggle")]
        [Authorize(Roles = "SoftwareDev")  ]
        public async Task<IActionResult> ToggleNombaAccount(string NombaAccountId)
        {
            var updateResult = await _service.NombaAccountService.ToggleNombaAccount(NombaAccountId);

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