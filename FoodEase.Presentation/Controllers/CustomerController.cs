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
    public class CustomerController : ControllerBase
    {
        private readonly IServiceManager _service;

        public CustomerController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all")]
        public async Task<IActionResult> GetCustomers()
        {
            var Customers = await _service.CustomerService.GetAllCustomer();

            return Ok(ResponseBuilder.BuildResponse(null, Customers.Data));
        }

       [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetCustomerByRestaurant(string restaurantId)
        {
            var centers = await _service.CustomerService.GetAllCustomerByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetCustomerById(string CustomerId)
        {
            var getResult = await _service.CustomerService.GetCustomer(CustomerId, false);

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

        [HttpGet("get-by-phone")]
        public async Task<IActionResult> GetCustomerByPhone(string restaurantId, string phoneNumber)
        {
            var getResult = await _service.CustomerService.GetCustomerByPhone(phoneNumber, restaurantId, false);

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

        [AllowAnonymous]
        [HttpPost("create-Customer")]
        public async Task<IActionResult> AddCustomer(AddCustomerDto model)
        {

            var addResult = await _service.UserService.CreateCustomer(model, true);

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
        [HttpPost("create-customer-to-assign")]
        public async Task<IActionResult> CreateCustomerToAssign(AddCustomerOrderDto model)
        {

            var addResult = await _service.UserService.CreateCustomerOrder(model, true);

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

        // //[AllowAnonymous]
        // [HttpPost("create-multi-Customer")]
        // public async Task<IActionResult> AddMultiCustomer(List<AddCustomerDto> model, string restaurantId)
        // {

        //     var addResult = await _service.UserService.CreateMultiCustomer(model, restaurantId, true);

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

        [AllowAnonymous]
        [HttpPut("update-Customer")]
        public async Task<IActionResult> UpdateCustomer(string CustomerId, UpdateCustomerDto model)
        {
            var result = await _service.CustomerService.UpdateCustomer(CustomerId, model);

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

        [HttpPost("initiate-reset-password")]
        public async Task<IActionResult> InitiateResetPassword(string email, CancellationToken token)
        {

            var addResult = await _service.UserService.InitiateResetCustomerPassword(email, token);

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

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(string email, string OTP, ResetPassword model, CancellationToken token)
        {

            var addResult = await _service.UserService.ResetCustomerPassword(email, OTP, model, token);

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
        public async Task<IActionResult> ToggleCustomer(string CustomerId)
        {
            var updateResult = await _service.CustomerService.ToggleCustomer(CustomerId);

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


        [HttpDelete("remove-Customer")]
        public async Task<IActionResult> RemoveCustomer(string CustomerId)
        {
            var deleteResult = await _service.CustomerService.RemoveCustomer(CustomerId);

            if (deleteResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", deleteResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, deleteResult.Data));
            }
        }
    }
}
