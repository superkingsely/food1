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
    public class PriceBookController : ControllerBase
    {
        private readonly IServiceManager _service;

        public PriceBookController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetPriceBooks()
        {
            var priceBook = await _service.PriceBookService.GetAllPriceBooks();

            return Ok(ResponseBuilder.BuildResponse(null, priceBook.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetPriceBooksByRestaurant(string restaurantId)
        {
            var priceBook = await _service.PriceBookService.GetAllPriceBooksByRestaurant(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, priceBook.Data));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetPriceBookById(string priceBookId)
        {
            var getResult = await _service.PriceBookService.GetPriceBook(priceBookId, false);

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

        [HttpPost("create-pricebook")]
        public async Task<IActionResult> AddPriceBook(AddPriceBookDto model)
        {

            var addResult = await _service.PriceBookService.AddPriceBook(model, true);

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

        [HttpPut("update-pricebook")]
        public async Task<IActionResult> UpdatePriceBook(string priceBookId, UpdatePriceBookDto model)
        {
            var result = await _service.PriceBookService.UpdatePriceBook(priceBookId, model);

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
        public async Task<IActionResult> TogglePriceBook(string priceBookId)
        {
            var updateResult = await _service.PriceBookService.TogglePriceBook(priceBookId);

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
