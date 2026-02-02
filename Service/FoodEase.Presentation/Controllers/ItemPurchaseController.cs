// using Entities.DataTransferObjects;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Service.Contracts;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace FoodEase.Presentation.Controllers
// {

//     [Route("api/v1/[controller]")]
//     [ApiController]
//     [Authorize]
//     public class ItemPurchaseController : ControllerBase
//     {
//         private readonly IServiceManager _service;

//         public ItemPurchaseController(IServiceManager service)
//         {
//             _service = service;
//         }

//         [AllowAnonymous]
//         [HttpGet("list-all")]
//         public async Task<IActionResult> GetItemPurchases()
//         {
//             var itemPurchase = await _service.ItemPurchaseService.GetAllItemPurchase();

//             return Ok(ResponseBuilder.BuildResponse(null, itemPurchase.Data));
//         }


//         [HttpGet("get-by-id")]
//         public async Task<IActionResult> GetItemPurchaseById(string itemPurchaseId)
//         {
//             var getResult = await _service.ItemPurchaseService.GetItemPurchase(itemPurchaseId, false);

//             if (getResult.Status == ResponseStatus.NotFound)
//             {
//                 ModelState.AddModelError("Notfound", getResult.Message);
//                 return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));
//             }
//             else
//             {
//                 return Ok(ResponseBuilder.BuildResponse(null, getResult.Data));
//             }
//         }

//         [HttpPost("create-itempurchase")]
//         public async Task<IActionResult> AddItemPurchase(AddItemPurchaseDto model)
//         {

//             var addResult = await _service.ItemPurchaseService.AddItemPurchase(model, true);

//             if (addResult.Status == ResponseStatus.Success)
//             {
//                 return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
//             }
//             else
//             {
//                 ModelState.AddModelError("Failed", addResult.Message);
//                 return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
//             }
//         }
//     }
// }
