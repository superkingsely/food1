using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [AllowAnonymous]

    public class DbDiagnosticsController : ControllerBase
    {
        private readonly IServiceManager _service;

        public DbDiagnosticsController(IServiceManager service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet("search-logs")]
        public async Task<IActionResult> SearchLogs(string logTerm)
        {
            var response = await _service.DbDiagnosticService.SearchLogs(logTerm);
            if (response is null)
            {
                ModelState.AddModelError("Notfound", null);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

        }


        [AllowAnonymous]
        [HttpGet("get-recent-log-files")]
        public async Task<IActionResult> RecentLogFiles(string resId)
        {
           var res = await _service.RestaurantService.GetRestaurant(resId, false);
           

            var response =  _service.DbDiagnosticService.GetRecentLogFiles();
            if (response is null)
            {
                ModelState.AddModelError("Notfound", null);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

           

        }

        [AllowAnonymous]
        [HttpGet("get-log-files")]
        public async Task<IActionResult> GetLogFiles(string resId)
        {
           var res = await _service.RestaurantService.GetRestaurant(resId, false);

            var response =  _service.DbDiagnosticService.GetJsonLogs(resId);
            if (response is null)
            {
                ModelState.AddModelError("Notfound", null);
                return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, response));
            }

           

        }


    }
}
