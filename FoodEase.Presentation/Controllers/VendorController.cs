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
    public class VendorController : ControllerBase
    {
        private readonly IServiceManager _service;

        public VendorController(IServiceManager service)
        {
            _service = service;
        }

        //[AllowAnonymous]
        // [HttpGet("list-all")]
        // public async Task<IActionResult> GetVendors()
        // {
        //     var vendor = await _service.VendorService.GetAllVendor();

        //     return Ok(ResponseBuilder.BuildResponse(null, vendor.Data));
        // }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetVendorByRestaurant(string restaurantId)
        {
            var centers = await _service.VendorService.GetAllVendorsByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, centers.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetVendorById(string vendorId)
        {
            var getResult = await _service.VendorService.GetVendor(vendorId, false);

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

        [HttpPost("create-vendor")]
        public async Task<IActionResult> AddVendor(AddVendorDto model)
        {

            var addResult = await _service.VendorService.AddVendor(model, true);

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

        [HttpPut("update-Vendor")]
        public async Task<IActionResult> UpdateVendor(string vendorId, UpdateVendorDto model)
        {
            var result = await _service.VendorService.UpdateVendor(vendorId, model);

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
        public async Task<IActionResult> ToggleVendor(string vendorId)
        {
            var updateResult = await _service.VendorService.ToggleVendor(vendorId);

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
