using Entities.DataTransferObjects;
using Entities.Utilities;
using Microsoft.AspNetCore.Authorization;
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
    public class ItemController : ControllerBase
    {
        private readonly IServiceManager _service;
        //private HttpClient httpClient;

        public ItemController(IServiceManager service)
        {
            _service = service;
        }

        [HttpGet("list-total-items")]
        public async Task<IActionResult> GetItems()
        {
            var items = await _service.ItemService.GetAllItems();
            var packages = await _service.ItemPackageService.GetAllPackages();
            var parents = await _service.ItemParentService.GetAllParents();
            //var recipes = await _service.ItemRecipeService.GetAllRecipes();

            if (items is null && parents is null && packages is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            var mappedResultParent = parents.Data;
            var mappedResultPackage = packages.Data;
            //var mappedRecipes = recipes.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent).Concat(mappedResultPackage);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-single-recipe-by-restaurant")]
        public async Task<IActionResult> GetSingRecByRestaurant(string restaurantId)
        {
            var items = await _service.ItemService.GetSingItemByRes(restaurantId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRestaurant(restaurantId, false);

            if (items is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;

            var finalList = mappedResult;

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-single-recipe-parent-by-restaurant")]
        public async Task<IActionResult> GetSingRecParByRes(string restaurantId)
        {
            var items = await _service.ItemService.GetSingItemByRes(restaurantId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByRestaurant(restaurantId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRestaurant(restaurantId, false);

            if (items is null  && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultParent = parents.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-recipe-by-restaurant")]
        public async Task<IActionResult> GetRecByRestaurant(string restaurantId)
        {
           
                var items = await _service.ItemService.GetRecipeItemByRes(restaurantId, false);
                //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRestaurant(restaurantId, false);

                if (items is null )
                {
                    return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
                }


                return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        
        }

        [HttpGet("list-components-by-restaurant")]
        public async Task<IActionResult> GetComponentByRestaurant(string restaurantId)
        {
            var items = await _service.ItemService.GetComponentItemByRes(restaurantId, false);
            

            if (items is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
        
            var finalList = mappedResult;

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        
        [HttpGet("list-total-items-by-rev-center")]
        public async Task<IActionResult> GetItemsByRevCenter(string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllItemByRevCenter(restaurantId, revenueCenterId, false);
            var packages = await _service.ItemPackageService.GetAllItemPackageByRevCenter(restaurantId, revenueCenterId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByRevCenter(restaurantId,revenueCenterId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRevCenter(restaurantId,revenueCenterId, false);

            if (items is null && parents is null && packages is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            var mappedResultParent = parents.Data;
            var mappedResultPackage = packages.Data;
            //var mappedResultRecipe = recipes.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent).Concat(mappedResultPackage);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-single-recipe-by-rev-center")]
        public async Task<IActionResult> GetSingRecByRevCenter(string restaurantId,string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllItemByRevCenter(restaurantId,revenueCenterId, false);
            // var packages = await _service.ItemPackageService.GetAllItemPackageByRevCenter(revenueCenterId, false);
            // var parents = await _service.ItemParentService.GetAllItemParentsByRevCenter(revenueCenterId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRevCenter(restaurantId,revenueCenterId, false);

            if (items is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;

            var finalList = mappedResult.Cast<object>();

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-single-recipe-parent-by-rev-center")]
        public async Task<IActionResult> GetSingRecParByRevCenter(string restaurantId,string revenueCenterId)
        {
            var items = await _service.ItemService.GetSingItemByRev(restaurantId,revenueCenterId, false);
            // var packages = await _service.ItemPackageService.GetAllItemPackageByRevCenter(revenueCenterId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByRevCenter(restaurantId,revenueCenterId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRevCenter(restaurantId,revenueCenterId, false);

            if (items is null  && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultParent = parents.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-all")]
        public async Task<IActionResult> GetSingleItems()
        {
            var items = await _service.ItemService.GetAllItems();
            

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [HttpGet("list-items-by-revenue-center")]
        public async Task<IActionResult> GetrevcenterItems(string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllItemByRevCenter(restaurantId,revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-items-by-restaurant")]
        public async Task<IActionResult> GetrestaurantItems(string restaurantId)
        {
            var items = await _service.ItemService.GetAllItemByRestaurant(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-menu-items")]
        public async Task<IActionResult> GetMenuItems(string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllMenuItemByRevCenter(restaurantId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        
        [HttpGet("POS-list-total-items-by-rev-center")]
        public async Task<IActionResult> POSGetItemsByRevCenter(string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.POSGetAllItemByRevCenter(restaurantId, revenueCenterId, false);
            var packages = await _service.ItemPackageService.POSGetAllItemPackageByRevCenter(restaurantId, revenueCenterId, false);
            var parents = await _service.ItemParentService.POSGetAllItemParentsByRevCenter(restaurantId, revenueCenterId, false);
            //var recipes = await _service.ItemRecipeService.POSGetAllItemRecipesByRevCenter(restaurantId, revenueCenterId, false);

            if (items is null && parents is null && packages is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            var mappedResultParent = parents.Data;
            var mappedResultPackage = packages.Data;
            //var mappedResultRecipe = recipes.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent).Concat(mappedResultPackage);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("Get-Call-Center-Item")]
        public async Task<IActionResult> CallCenterItem(string restaurantId, string revenueCenterId, string sourceId)
        {
            var items = await _service.ItemService.GetCallCenterItems(restaurantId, revenueCenterId, sourceId, false);
            var packages = await _service.ItemPackageService.GetCallCenterPackages(restaurantId, revenueCenterId, sourceId, false);
            var parents = await _service.ItemParentService.POSGetAllItemParentsByRevCenter(restaurantId, revenueCenterId, false);

            if (items is null && parents is null && packages is null )
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            var mappedResultParent = parents.Data;
            var mappedResultPackage = packages.Data;
            //var mappedResultRecipe = recipes.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultParent).Concat(mappedResultPackage);

            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }


        [AllowAnonymous]
        [HttpGet("list-total-items-by-restaurant")]
        public async Task<IActionResult> GetItemsByRestaurant(string restaurantId, int page, int perPage)
        {
            var items = await _service.ItemService.GetAllItemByRestaurant(restaurantId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRestaurant(restaurantId, false);
            var packages = await _service.ItemPackageService.GetAllItemPackageByRestaurant(restaurantId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByRestaurant(restaurantId, false);

            if (items is null && packages is null && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var count = items.Data.Count + packages.Data.Count + parents.Data.Count;

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = packages.Data;
            var mappedResultParent = parents.Data;
            

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);

            var paginated = finalList.Paginate(page, perPage);



            return Ok(ResponseBuilder.BuildResponse(null, Pagination.GetPagedData(paginated.ToList(), page, perPage, count)));
        }

        [HttpGet("whatsapp-office")]
        public async Task<IActionResult> WhatsappOfficeItems(string restaurantId, int page, int perPage)
        {
            var items = await _service.ItemService.WhatsappOfficeItems(restaurantId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByRestaurant(restaurantId, false);
            // var packages = await _service.ItemPackageService.GetAllItemPackageByRestaurant(restaurantId, false);
            // var parents = await _service.ItemParentService.GetAllItemParentsByRestaurant(restaurantId, false);

            if (items is null) //&& packages is null && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var count = items.Data.Count(); //+ packages.Data.Count + parents.Data.Count;

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            // var mappedResultPackage = packages.Data;
            // var mappedResultParent = parents.Data;


            var finalList = mappedResult.Cast<object>();//.Concat(mappedResultPackage).Concat(mappedResultParent);

            var paginated = finalList.Paginate(page, perPage);



            return Ok(ResponseBuilder.BuildResponse(null, Pagination.GetPagedData(paginated.ToList(), page, perPage, count)));
        }

        [HttpGet("whatsapp-catalog")]
        public async Task<IActionResult> AddToCatalog(string restaurantId)
        {
            var items = await _service.ItemService.AddToCatalog(restaurantId, false);

            if (items is null) //&& packages is null && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            // var count = items.Data.Count(); //+ packages.Data.Count + parents.Data.Count;

            // var mappedResult = items.Data;

            // var finalList = mappedResult.Cast<object>();


            return Ok(ResponseBuilder.BuildResponse(null, items.Message));
        }


        
        [HttpGet("list-stock-items-by-restaurant")]
        public async Task<IActionResult> GetStockItemsByRestaurant(string restaurantId, string locationId)
        {
            var items = await _service.ItemService.GetStockItemsByRestaurant(restaurantId, locationId, false);


            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [AllowAnonymous]
        [HttpGet("list-items-by-item-class")]
        public async Task<IActionResult> GetItemsByClass(string itemClassId,string revenueCenterId, string sourceId)
        {
            var items = await _service.ItemService.GetAllItemByItemClass(itemClassId, revenueCenterId, sourceId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByItemClass(itemClassId, revenueCenterId, false);
            var packages = await _service.ItemPackageService.GetAllItemPackagesByItemClass(itemClassId, revenueCenterId, sourceId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByItemClass(itemClassId, revenueCenterId, sourceId, false);

            if (items is null && packages is null && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = packages.Data;
            var mappedResultParent = parents.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);


            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-items-by-item-group")]
        public async Task<IActionResult> GetItemsByGroup(string itemGroup,string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllItemByItemGroup(itemGroup, revenueCenterId, false);
            //var recipes = await _service.ItemRecipeService.GetAllItemRecipesByItemGroup(itemGroup, revenueCenterId, false);
            var packages = await _service.ItemPackageService.GetAllItemPackagesByItemGroup(itemGroup, revenueCenterId, false);
            var parents = await _service.ItemParentService.GetAllItemParentsByItemGroup(itemGroup, revenueCenterId, false);

            if (items is null && packages is null && parents is null)
            {
                return Ok(ResponseBuilder.BuildResponse(null, "No Content"));
            }

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = packages.Data;
            var mappedResultParent = parents.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);


            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [HttpGet("list-items-by-class-group")]
        public async Task<IActionResult> GetItemsByClassGroup(string toppingClassId, string itemGroup,string revenueCenterId)
        {
            var items = await _service.ItemService.GetAllItemByClassGroup(toppingClassId, itemGroup, revenueCenterId, false);
            

            var mappedResult = items.Data;
          
           


            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }
        
        [AllowAnonymous]
        [HttpGet("list-items-by-source")]
        public async Task<IActionResult> GetItemsBySource(string sourceId, string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.CachedGetAllItemBySource(sourceId, restaurantId, revenueCenterId, false);
            var pack = await _service.ItemPackageService.CachedGetCallCenterPackages(restaurantId, revenueCenterId, sourceId, false);
            var par = await _service.ItemParentService.CachedGetAllItemParentsBySource(restaurantId, sourceId, revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = pack.Data;
            var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("slide-items-by-source")]
        public async Task<IActionResult> GetSlideItemsBySource(string sourceId, string restaurantId, string revenueCenterId)
        {
            var items = await _service.ItemService.GetSlideShowItemBySource(sourceId, restaurantId, revenueCenterId, false);
            var pack = await _service.ItemPackageService.GetSlideCallCenterPackages(restaurantId, revenueCenterId, sourceId, false);
            var par = await _service.ItemParentService.GetAllSlideItemParentsBySource(restaurantId, sourceId, revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = pack.Data;
            var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("list-discount-items-by-source")]
        public async Task<IActionResult> GetDiscountItemsBySource(string restaurantId, string revenueCenterId)
        {
            var items = await _service.PriceListService.GetAllDiscountItems(restaurantId, revenueCenterId, false);
            var pack = await _service.PriceListService.GetAllDiscountPackages(restaurantId, revenueCenterId, false);
            var par = await _service.PriceListService.GetAllDiscountParents(restaurantId, revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = pack.Data;
            var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("list-non-discount-items-by-source")]
        public async Task<IActionResult> GetNonDiscountItemsBySource(string restaurantId, string revenueCenterId)
        {
            var items = await _service.PriceListService.GetNonDiscountItems(restaurantId, revenueCenterId, false);
            var pack = await _service.PriceListService.GetNonDiscountPackages(restaurantId, revenueCenterId, false);
            var par = await _service.PriceListService.GetNonDiscountParents(restaurantId,revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = pack.Data;
            var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("web-discount-items")]
        public async Task<IActionResult> GetWebDiscountItemsBySource(string sourceId, string restaurantId, string revenueCenterId)
        {
            var items = await _service.PriceListService.WebDiscountItems(sourceId, restaurantId, revenueCenterId, false);
            var pack = await _service.PriceListService.GetWebDiscountPackages(restaurantId, revenueCenterId, sourceId, false);
            var par = await _service.PriceListService.GetWebDiscountParents(restaurantId, sourceId, revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = pack.Data;
            var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }

        [AllowAnonymous]
        [HttpGet("whatsapp-items")]
        public async Task<IActionResult> GetWhatsappItems(string sourceId, string restaurantId, string revenueCenterId, [FromQuery] List<string> itemIds)
        {
            var items = await _service.PriceListService.WhatsappDiscountItems(sourceId, restaurantId, revenueCenterId, itemIds, false);
            // var pack = await _service.PriceListService.GetWebDiscountPackages(restaurantId, revenueCenterId, sourceId, false);
            // var par = await _service.PriceListServic e.GetWebDiscountParents(restaurantId, sourceId, revenueCenterId, false);

            var mappedResult = items.Data;
            //var mappedResultRecipe = recipes.Data;
            // var mappedResultPackage = pack.Data;
            // var mappedResultParent = par.Data;

            var finalList = mappedResult.Cast<object>();//.Concat(mappedResultPackage).Concat(mappedResultParent);



            return Ok(ResponseBuilder.BuildResponse(null, finalList));
        }


        [HttpGet("list-all-order-items-daily")]
        public async Task<IActionResult> GetOrdersPerDay(string restaurantId)
        {
            var orders = await _service.ItemService.GetAllItemOrdersPerDay(restaurantId, true);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }
        
        [HttpGet("transformable-items")]
        public async Task<IActionResult> GetTransformableItems(string restaurantId)
        {
            var items = await _service.ItemService.TransformableItems(restaurantId, true);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [HttpGet("list-order-items-by-order")]
        public async Task<IActionResult> GetItemOrders(string orderId)
        {
            var items = await _service.ItemService.GetAllItemOrdersByOrder(orderId, false);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }

        [HttpGet("list-daily-order-items-by-prep-area")]
        public async Task<IActionResult> GetItemOrdersByPrepArea(string prepAreaId)
        {
            var items = await _service.ItemService.GetAllItemOrdersByPrepArea(prepAreaId, false);

            return Ok(ResponseBuilder.BuildResponse(null, items.Data));
        }


        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetItemById(string itemId)
        {
            var getResult = await _service.ItemService.GetItem(itemId, false);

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

        [HttpGet("get-by-id-lite")]
        public async Task<IActionResult> GetItemByIdLite(string itemId)
        {
            var getResult = await _service.ItemService.GetItemLite(itemId, false);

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

        [HttpGet("get-by-name")]
        public async Task<IActionResult> GetItemByName(string name, string restaurantId)
        {
            var getResult = await _service.ItemService.GetByName(restaurantId, name, false);
            var packages = await _service.ItemPackageService.GetByName(restaurantId, name, false);
            var parents = await _service.ItemParentService.GetByName(restaurantId, name, false);

            var count = getResult.Data.Count + packages.Data.Count + parents.Data.Count;

            var mappedResult = getResult.Data;
            //var mappedResultRecipe = recipes.Data;
            var mappedResultPackage = packages.Data;
            var mappedResultParent = parents.Data;
            

            var finalList = mappedResult.Cast<object>().Concat(mappedResultPackage).Concat(mappedResultParent);


           
            return Ok(ResponseBuilder.BuildResponse(null, finalList));
            
        }

        [AllowAnonymous]
        [HttpPost("create-item")]
        public async Task<IActionResult> AddItem(AddItemDtoV2 model)
        {

            var addResult = await _service.ItemService.AddItem(model, true);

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

        [HttpPost("create-multiple")]
        public async Task<IActionResult> AddMultiItem(List<AddItemDtoV2> model)
        {

            var addResult = await _service.ItemService.AddMultipleItems(model, true);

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

        [HttpPost("bulk-upload")]
        public async Task<IActionResult> BulkUpload([FromQuery] BulkUploadItemDto model)
        {

            var addResult = await _service.ItemService.BulkUploadItem(model, true);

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

        [HttpPost("add-all-to-rev-center")]
        public async Task<IActionResult> AddAllItemsToRev(ItemToRevsDto model)
        {

            var addResult = await _service.ItemService.AddItemtorev(model, true);
            var packResult = await _service.ItemPackageService.AddItemPackageToRevs(model, true);
            var parResult = await _service.ItemParentService.AddItemParentToRevs(model, true);

            if (packResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", packResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

            if (parResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", parResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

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

        [HttpPost("add-call-center")]
        public async Task<IActionResult> AddAToRev(string restaurantId, string sourceId)
        {
            var addResult = await _service.ItemService.AddCallCenter(restaurantId, sourceId, true);
           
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

        [HttpPut("update-item")]
        public async Task<IActionResult> UpdateItem(string itemId, UpdateItemDtoV2 model)
        {
            var loggedInUserId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier); //User?.Claims?.FirstOrDefault(x => x.Type == "userId")?.Value;
            var result = await _service.ItemService.UpdateItem(itemId, loggedInUserId, model);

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

        [HttpPost("add-slide-images")]
        public async Task<IActionResult> AddSlideImages(string itemId, List<AddSlideImageDto> images)
        {

            var addResult = await _service.ItemService.AddSlideImages(itemId, images);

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

        [HttpPatch("update-images")]
        public async Task<IActionResult> UpdateSlideImages(string itemId, MigUpdateItemDtoV2 model)
        {

            var addResult = await _service.ItemService.MigUpdateItem(itemId, model);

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
        public async Task<IActionResult> ToggleItem(string itemId)
        {
            var updateResult = await _service.ItemService.ToggleItem(itemId);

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

        [HttpPatch("toggle-all")]
        public async Task<IActionResult> ToggleItems(string itemId, string itemPackageId, string itemParentId, string itemRecipeId)
        {
            if (itemId is not null)
            {
                var updateResult = await _service.ItemService.ToggleItem(itemId);
                
                if (updateResult.Status == ResponseStatus.Success)
                {   
                    return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data));
                    
                }

                ModelState.AddModelError("Failed", updateResult.Message);
                    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
           else
           {
            var package = await _service.ItemPackageService.ToggleItemPackage(itemPackageId);

            if (itemPackageId is not null)
            {
                if (package.Status == ResponseStatus.Success)
                {
                    return Ok(ResponseBuilder.BuildResponse(null, package.Data));
                }

                ModelState.AddModelError("Failed", package.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                
            }
            else
            {
                var recipe = await _service.ItemRecipeService.ToggleItemRecipe(itemRecipeId);

                if (itemRecipeId is not null)
                {
                    if (recipe.Status == ResponseStatus.Success)
                    {
                        return Ok(ResponseBuilder.BuildResponse(null, recipe.Data));
                    }

                ModelState.AddModelError("Failed", recipe.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                
                }

            }
            
                var parent = await _service.ItemParentService.ToggleItemParent(itemParentId);
                    
                    if (parent.Status != ResponseStatus.Success)
                    {
                        ModelState.AddModelError("Failed", parent.Message);
                        return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                    }
                return Ok(ResponseBuilder.BuildResponse(null, parent.Data));
            }

            
        
        }

        [HttpPatch("Reject-Item")]
        public async Task<IActionResult> RejectItem(RejectItem model)
        {
            var updateResult = await _service.ItemService.RejectItem(model);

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

        [HttpPatch("Fulfill-Item")]
        public async Task<IActionResult> FulfillItem(string itemOrderId)
        {
            var updateResult = await _service.ItemService.FulfillItem(itemOrderId);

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

        [HttpPatch("Ready-Item")]
        public async Task<IActionResult> ReadyItem(string itemOrderId)
        {
            var updateResult = await _service.ItemService.ReadyItem(itemOrderId);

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
