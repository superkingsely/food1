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
    public class ReservationController : ControllerBase
    {
        private readonly IServiceManager _service;

        public ReservationController(IServiceManager service)
        {
            _service = service;
        }

        
        [HttpGet("list-all")]
        public async Task<IActionResult> GetReservations()
        {
            var Reservations = await _service.ReservationService.GetAllReservations();

            return Ok(ResponseBuilder.BuildResponse(null, Reservations.Data));
        }

        [HttpGet("list-all-by-restaurant")]
        public async Task<IActionResult> GetReservationsByRestaurant(string restaurantId)
        {
            var Reservations = await _service.ReservationService.GetAllReservationsByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, Reservations.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetReservationById(string reservationId)
        {
            var getResult = await _service.ReservationService.GetReservation(reservationId, false);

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

        [HttpPost("create-reservation")]
        public async Task<IActionResult> AddReservation(AddReservationDto model)
        {

            var addResult = await _service.ReservationService.AddReservation(model, true);

            if (addResult.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                
            }

            var readyTable = await _service.TableService.ReserveTable(model.TableId);

            if (readyTable.Status == ResponseStatus.Failed)
            {
                ModelState.AddModelError("Failed", readyTable.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            
              return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            

           
        }

        [HttpPut("update-Reservation")]
        public async Task<IActionResult> UpdateReservation(string ReservationId, UpdateReservationDto model)
        {
            var result = await _service.ReservationService.UpdateReservation(ReservationId, model);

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
        public async Task<IActionResult> ToggleReservation(string reservationId)
        {
            var updateResult = await _service.ReservationService.ToggleReservation(reservationId);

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

        [HttpDelete("delete-Reservation")]
        public async Task<IActionResult> DeleteReservation(string reservationId)
        {
            var result = await _service.ReservationService.RemoveReservation(reservationId);

            if (result.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, result.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }
    }
}
