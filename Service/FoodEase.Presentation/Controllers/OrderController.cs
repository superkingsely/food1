using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Entities.Utilities;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;

namespace FoodEase.Presentation.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IServiceManager _service;

        public OrderController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("list-all")]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _service.OrderService.GetAllOrders();

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-ready-orders")]
        public async Task<IActionResult> GetReadyOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetAllReadyOrders(restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-non-ready-orders")]
        public async Task<IActionResult> GetNonReadyOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetNonReadyOrders(restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }
        
        [HttpGet("firestore-orders")]
        public async Task<IActionResult> GetFireStoreOrders([FromQuery]FireStoreOrders orders)
        {
            var result = await _service.OrderService.FireStoreOrders(orders);

            return Ok(ResponseBuilder.BuildResponse(null, result.Data));
        }

        [HttpGet("list-all-unpaid-orders")]
        public async Task<IActionResult> GetUnpaidOrders(string revenueCenterId)
        {
            var orders = await _service.OrderService.GetUnpaidOrders(revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-unpaid-orders-by-rev")]
        public async Task<IActionResult> GetUnpaidOrdersByRev(string revenueCenterId)
        {
            var orders = await _service.OrderService.GetUnpaidOrdersByRev(revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-unpaid-orders-by-restaurant")]
        public async Task<IActionResult> GetUnpaidOrdersByRestaurant(string restaurantId)
        {
            var orders = await _service.OrderService.GetUnpaidOrderByRestaurant(restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("paid-web-orders")]
        public async Task<IActionResult> PaidWebOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetPaidWebOrders(restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("online-orders")]
        public async Task<IActionResult> OnlineOrders([FromQuery]DateFilter model, string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetOnlineOrders(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("kds-orders")]
        public async Task<IActionResult> KdsOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.KdsOrders(restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("daily-orders")]
        public async Task<IActionResult> DailyOrders(string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.DailyOrders(restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("kds-search")]
        public async Task<IActionResult> KdsSearch(string restaurantId, string revenueCenterId, string slug)
        {
            var orders = await _service.OrderService.SearchBySlug(restaurantId, revenueCenterId, slug, false);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-unpaid-orders-by-staff")]
        public async Task<IActionResult> GetUnpaidOrdersByStaff(string revenueCenterId, string staffId)
        {
            var orders = await _service.OrderService.GetUnpaidOrdersByStaff(revenueCenterId,staffId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-orders-by-staff")]
        public async Task<IActionResult> GetOrdersByStaff([FromQuery]DateTimeFilter model, string staffId)
        {
            var orders = await _service.OrderService.GetOrdersByStaff(model,staffId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("pos-list-all-orders-by-staff")]
        public async Task<IActionResult> POSGetOrdersByStaff([FromQuery]DateFilter model, string staffId)
        {
            var orders = await _service.OrderService.POSGetOrdersByStaff(model,staffId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }


        [HttpGet("orders-by-customer")]
        public async Task<IActionResult> OrdersByCustomer([FromQuery]DateFilter model, string customerId ,int page, int perPage)
        {
            var orders = await _service.OrderService.GetOrdersByCustomer(model, customerId, page, perPage);
            if (orders.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Empty", orders.Message );
                return Ok(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        
            var paginatedData = Pagination.GetPagedData(orders.Data, page, perPage, orders.Total);

            return Ok(ResponseBuilder.BuildResponse(null, paginatedData));
        }

        [HttpGet("list-all-orders-by-number")]
        public async Task<IActionResult> GetOrdersByNumber([FromQuery]DateFilter model, string restaurantId, string phoneNumber)
        {
            var orders = await _service.OrderService.GetOrdersByNumber(model, restaurantId, phoneNumber);

            return Ok(ResponseBuilder.BuildResponse(null, orders));
        }

        [HttpGet("list-all-orders-by-res")]
        public async Task<IActionResult> GetOrdersByRes(string restaurantId)
        {
            var orders = await _service.OrderService.GetAllOrdersByRes(restaurantId, false);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-orders-by-revenue-center")]
        public async Task<IActionResult> GetOrdersByRev(string revenueCenterId)
        {
            var orders = await _service.OrderService.GetAllOrdersByRevCenter(revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-orders-by-table")]
        public async Task<IActionResult> GetTableOrders(string revenueCenterId, string tableId)
        {
            var orders = await _service.OrderService.GetAllOrdersByTableId(tableId, revenueCenterId, false);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("list-all-refunds")]
        public async Task<IActionResult> GetRefunds([FromQuery] DateFilter model,string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetRefundOrders(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("get-refunds")]
        public async Task<IActionResult> GetAllRefunds([FromQuery] DateFilter model,string restaurantId, string revenueCenterId)
        {
            var orders = await _service.OrderService.GetAllRefund(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, orders.Data));
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetOrderById(string orderId)
        {
            var getResult = await _service.OrderService.GetOrder(orderId, false);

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
        [HttpGet("get-by-slug")]
        public async Task<IActionResult> GetOrderBySlug(string slug)
        {
            var getResult = await _service.OrderService.GetOrderBySlug(slug, false);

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

        [HttpGet("kds-get-by-slug")]
        public async Task<IActionResult> kdsGetOrderBySlug(string slug)
        {
            var getResult = await _service.OrderService.GetKdsOrderBySlug(slug, false);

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

        [HttpPost("create-order")]
        public async Task<IActionResult> AddOrder(AddOrderDto model)
        {
            var addResult = await _service.OrderService.AddOrder(model, true);

            if (addResult.Status == ResponseStatus.Success)
            { 
                // await _service.OrderNotificationService.CreateOrderNotification(addResult.Data.CreatedById, new
                // {
                //     addResult.Data.Id,
                //     addResult.Data.OrderStatus,
                //     addResult.Data.CustomerName,
                //     CreatedAt = DateTime.UtcNow,
                //     Message = $"New order {addResult.Data.Slug} created for {addResult.Data.CustomerName} in {addResult.Data.RevenueCenter}"
                // });

            //    var notif = await _service.WhatsappNotifService.SendNotification(new SendOrderNotifDto ()
            //    {
            //        OrderId = addResult.Data.Id,
            //        Slug = addResult.Data.Slug,
            //        OrderStatus = addResult.Data.OrderStatus,
            //        CustomerName = addResult.Data.CustomerName,
            //        TotalAmount = addResult.Data.TotalAmount.ToString(),
            //        RevenueCenter = addResult.Data.RevenueCenter,
            //        RevenueCenterId = addResult.Data.RevenueCenterId,
            //        RestaurantId = addResult.Data.RestaurantId,
            //        //Restaurant = addResult.Data.Restaurant,
            //        CreatedAt = DateTime.UtcNow,
            //        //Message = $"New order {addResult.Data.Slug} created for {addResult.Data.CustomerName} in {addResult.Data.RevenueCenter}"
            //    });

                //var session = await _service.SessionService.ResolveSession(addResult.Data.se, model.RestaurantId, true);

                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("web-order")]
        public async Task<IActionResult> WebOrder(WebOrderDto model)
        {
            var addResult = await _service.OrderService.WebOrder(model, true);

            if (addResult.Status == ResponseStatus.Success)
            {
                var order = await _service.OrderService.GetOrder(addResult.Data.OrderId, false);
                var notif = await _service.WhatsappNotifService.SendNotification(new SendOrderNotifDto()
                {
                    OrderId = order.Data.Id,
                    Slug = order.Data.Slug,
                    OrderStatus = order.Data.OrderStatus,
                    CustomerName = order.Data.CustomerName,
                    TotalAmount = order.Data.TotalAmount.ToString(),
                    RevenueCenter = order.Data.RevenueCenter,
                    RevenueCenterId = order.Data.RevenueCenterId,
                    RestaurantId = order.Data.RestaurantId,
                    //Restaurant = order.Data.Restaurant,
                    CreatedAt = DateTime.UtcNow,
                });

                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("whatsapp-order")]
        public async Task<IActionResult> WhatsappOrder(WhatsappOrderDto model)
        {
            var addResult = await _service.OrderService.WhatsappOrder(model, true);

            if (addResult.Status == ResponseStatus.Success)
            { 
                var order = await _service.OrderService.GetOrder(addResult.Data.OrderId, false);
                var notif = await _service.WhatsappNotifService.SendNotification(new SendOrderNotifDto ()
               {
                   Slug = order.Data.Slug,
                   OrderStatus = order.Data.OrderStatus,
                   CustomerName = order.Data.CustomerName,
                   TotalAmount = order.Data.TotalAmount.ToString(),
                   RevenueCenter = order.Data.RevenueCenter,
                   CreatedAt = DateTime.UtcNow,
                   //Message = $"New order {addResult.Data.Slug} created for {addResult.Data.CustomerName} in {addResult.Data.RevenueCenter}"
               });
                
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("synergy-order")]
        public async Task<IActionResult> SynergyOrder(WebOrderDto model, CancellationToken token)
        {
            var addResult = await _service.OrderService.SynergyOrder(model, true, token);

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

        [HttpPost("call-center-order")]
        public async Task<IActionResult> CallCenterOrder(WebOrderDto model)
        {
            var addResult = await _service.OrderService.CallCenterOrder(model, true);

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

        [HttpPost("sessionless-order")]
        public async Task<IActionResult> OrderNoSession(AddOrderDto model)
        {
            var addResult = await _service.OrderService.OrderNoSession(model, true);

            if (addResult.Status == ResponseStatus.Success)
            { 
                //var session = await _service.SessionService.ResolveSession(addResult.Data.se, model.RestaurantId, true);
                
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPost("add-item-to-order")]
        public async Task<IActionResult> AddItemToOrder(AddOrderItemDto model)
        {
            var addResult = await _service.OrderService.AddItemToOrder(model, true);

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

        [HttpPost("add-offline-orders")]
        public async Task<IActionResult> AddOffline(List<AddOfflineOrderDto> model)
        {
            var addResult = await _service.OrderService.AddOfflineOrders(model, true);

            if (addResult.Status == ResponseStatus.Success)
            { 
                // var res = await _service.RestaurantService.GetRestaurant(addResult.Data.RestaurantId, true);
                // if(res.Data.KDSEnabled)
                // {
                //     var notif = await _service.WhatsappNotifService.SendNotification(new SendOrderNotifDto()
                //     {
                //         OrderId = addResult.Data.Id,
                //         Slug = addResult.Data.Slug,
                //         OrderStatus = addResult.Data.OrderStatus,
                //         CustomerName = addResult.Data.CustomerName,
                //         TotalAmount = addResult.Data.TotalAmount.ToString(),
                //         RevenueCenter = addResult.Data.RevenueCenter,
                //         RevenueCenterId = addResult.Data.RevenueCenterId,
                //         RestaurantId = addResult.Data.RestaurantId,
                //         //Restaurant = order.Data.Restaurant,
                //         CreatedAt = DateTime.UtcNow,
                //     });
                // }
                return Ok(ResponseBuilder.BuildResponse(null, addResult.Message));
            }
            else
            {
                ModelState.AddModelError("Failed", addResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPost("add-items-to-order")]
        public async Task<IActionResult> AddItemsToOrder(string orderId, List<AddOrderItemDto> model)
        {
            var addResult = await _service.OrderService.AddItemsToOrder(orderId, model, true);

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

        [HttpPost("split-order")]
        public async Task<IActionResult> SplitOrder(string orderId, SplitOrderDto model)
        {
            var addResult = await _service.OrderService.SplitOrder(orderId, model, true);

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

        [HttpPost("merge-order")]
        public async Task<IActionResult> MergeOrder(string orderId, MergeOrderDto model)
        {
            var addResult = await _service.OrderService.MergeOrder(orderId, model, true);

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

        [HttpPut("adjust-quantity")]
        public async Task<IActionResult> AdjustQuantity(string itemOrderId, [FromQuery]int adjustQuantity, [FromQuery] decimal itemAmount )
        {
            var removeItem = await _service.OrderService.AdjustQuantity(itemOrderId, adjustQuantity, itemAmount);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

        }

        [HttpPatch("remove-item-from-order")]
        public async Task<IActionResult> RemoveItem(string itemOrderId, string itemId, string itemParentId, string itemPackageId, string itemRecipeId)
        {
            var removeItem = await _service.OrderService.RemoveItemFromOrder(itemOrderId, itemId, itemParentId, itemPackageId, itemRecipeId);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

        }

        [HttpPatch("pos-remove-item-from-order")]
        public async Task<IActionResult> RemoveItem(string itemOrderId, RemoveItemFromOrderDto model)
        {
            var removeItem = await _service.OrderService.RemoveItemsFromOrder(itemOrderId, model);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }

        }

        [HttpPatch("remove-item-package-from-order")]
        public async Task<IActionResult> RemoveItemPackage(string itemOrderId)
        {
            var removeItem = await _service.OrderService.RemoveItemPackageFromOrder(itemOrderId);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            
        }

        [HttpPatch("remove-item-parent-from-order")]
        public async Task<IActionResult> RemoveItemParent(string itemOrderId)
        {
            var removeItem = await _service.OrderService.RemoveItemParentFromOrder(itemOrderId);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            
        }

        [HttpPatch("remove-item-recipe-from-order")]
        public async Task<IActionResult> RemoveItemRecipe(string itemOrderId)
        {
            var removeItem = await _service.OrderService.RemoveItemRecipeFromOrder(itemOrderId);

            if (removeItem.Status == ResponseStatus.Success)
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeItem.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", removeItem.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            
        }

        //[HttpPut("update-Order")]
        //public async Task<IActionResult> UpdateOrder(string OrderId, UpdateOrderDto model)
        //{
        //    var result = await _service.OrderService.UpdateOrder(OrderId, model);

        //    if (result.Status == ResponseStatus.Success)
        //    {
        //        return Ok(ResponseBuilder.BuildResponse(null, result.Data));
        //    }
        //    else
        //    {
        //        ModelState.AddModelError("Failed", result.Message);
        //        return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
        //    }
        //}

        
        [HttpPatch("void-order")]
        [ProducesResponseType(typeof(GlobalResponse<object>), StatusCodes.Status403Forbidden)]
        //[Authorize(Roles = "Admin,Manager,Supervisor,Cashier,SoftwareDev")]
        public async Task<IActionResult> VoidOrder(VoidOrder model)
        {
            var updateResult = await _service.OrderService.VoidOrder(model);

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

        [HttpPut("update-Order")]
        public async Task<IActionResult> UpdateOrder(string orderId, UpdateOrderDto model)
        {
            var result = await _service.OrderService.UpdateOrder(orderId, model);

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

        [HttpPut("order-payment")]
        //[Authorize(Roles = "Admin,Manager,Supervisor,Cashier,Barista,SoftwareDev")]
        public async Task<IActionResult> PayForOrder(string orderId, OrderPaymentDto model)
        {
            var result = await _service.OrderService.OrderPayment(orderId, model);

            if (result.Status == ResponseStatus.Success)
            {  
                var order = await _service.OrderService.GetOrder(orderId, true);
                var setting = await _service.RevenueCenterService.GetRevenueCenter(order.Data.RevenueCenterId, true);
                var res = await _service.RestaurantService.GetRestaurant(order.Data.RestaurantId, true);
                
                if(res.Data.KDSEnabled)
                {
                    var notif = await _service.WhatsappNotifService.SendNotification(new SendOrderNotifDto()
                    {
                        OrderId = order.Data.Id,
                        Slug = order.Data.Slug,
                        OrderStatus = order.Data.OrderStatus,
                        CustomerName = order.Data.CustomerName,
                        TotalAmount = order.Data.TotalAmount.ToString(),
                        RevenueCenter = order.Data.RevenueCenter,
                        RevenueCenterId = order.Data.RevenueCenterId,
                        RestaurantId = order.Data.RestaurantId,
                        //Restaurant = order.Data.Restaurant,
                        CreatedAt = DateTime.UtcNow,
                    });
                }


                if (setting.Data.StockControl)
                {
                    //await Task.Run(() => BackgroundJob.Enqueue(() => _service.ItemStoreLocationService.TakeStock(order.Data.RestaurantId)));
                    await _service.ItemStoreLocationService.TakeStock(order.Data.RestaurantId);
                }

                
                var session = await _service.SessionService.ResolveSession(order.Data.SessionId, order.Data.RestaurantId, true);
                if (model.DiscountCode is not null)
                {   
                    var addCount = await _service.DiscountCodeService.AddUse(model.DiscountCode, result.Data.Id);
                    if (addCount.Status != ResponseStatus.Success)
                    {
                        ModelState.AddModelError("Failed", addCount.Message);
                        return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                    }
                   
                }
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpPut("whatsapp-order-payment")]
        //[Authorize(Roles = "Admin,Manager,Supervisor,Cashier,Barista,SoftwareDev")]
        public async Task<IActionResult> PayForWhatsappOrder(string orderId)
        {
            var result = await _service.OrderService.WhatsappOrderPayment(orderId);

            if (result.Status == ResponseStatus.Success)
            {  
                var order = await _service.OrderService.GetOrder(orderId, true);
                // var setting = await _service.RevenueCenterService.GetRevenueCenter(order.Data.RevenueCenterId, true);


                // if (setting.Data.StockControl)
                // {
                //     //await Task.Run(() => BackgroundJob.Enqueue(() => _service.ItemStoreLocationService.TakeStock(order.Data.RestaurantId)));
                //     await _service.ItemStoreLocationService.TakeStock(order.Data.RestaurantId);
                // }

                
                var session = await _service.SessionService.ResolveSession(order.Data.SessionId, order.Data.RestaurantId, true);
                // if (model.DiscountCode is not null)
                // {   
                //     var addCount = await _service.DiscountCodeService.AddUse(model.DiscountCode, result.Data.Id);
                //     if (addCount.Status != ResponseStatus.Success)
                //     {
                //         ModelState.AddModelError("Failed", addCount.Message);
                //         return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                //     }
                //     // var useDiscountCode = await _service.DiscountCodeService.SetAsUsed(model.DiscountCode,result.Data.Id);
                //     // if (useDiscountCode.Status != ResponseStatus.Success)
                //     // { 
                //     //     ModelState.AddModelError("Failed", useDiscountCode.Message);
                //     //     return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
                //     // }
                // }
                return Ok(ResponseBuilder.BuildResponse(null, result.Data));
            }
            else
            {
                ModelState.AddModelError("Failed", result.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        [HttpGet("get-daily-amount-sold-filter")]
        public async Task<IActionResult> AmountSoldFilter([FromQuery] DateFilter model, string staffId)
        {
            var result = await _service.OrderService.GetOrderAmountFilter(model, staffId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("get-daily-amount-sold")]
        public async Task<IActionResult> AmountSold(string staffId)
        {
            var result = await _service.OrderService.GetOrderAmount(staffId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("get-daily-amount-sold-quick-service")]
        public async Task<IActionResult> AmountSoldQuickService(string staffId)
        {
            var result = await _service.OrderService.GetOrderAmountQuickService(staffId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("get-daily-amount-by-channel")]
        public async Task<IActionResult> AmountSoldByChannel(string staffId, string revenueCenterId)
        {
            var result = await _service.OrderService.GetOrderAmountByChannel(staffId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("get-sales")]
        public async Task<IActionResult> Sales(string restaurantId)
        {
            var result = await _service.OrderService.GetSales(restaurantId);

                return Ok(ResponseBuilder.BuildResponse(null, result));
            
        }

        [HttpGet("get-daily-sales")]
        public async Task<IActionResult> DailySales(string restaurantId)
        {
            var result = await _service.OrderService.GetDailySales(restaurantId);

                return Ok(ResponseBuilder.BuildResponse(null, result));
            
        }

        [HttpGet("get-revenue")]
        public async Task<IActionResult> Revenue([FromQuery] DateFilter model, string restaurantId)
        {
            var result = await _service.OrderService.GetRevenueByRes(model,restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("revenue-report")]
        public async Task<IActionResult> RevenueReport([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var result = await _service.OrderService.RevenueReport(model,restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, result));

        }

        [AllowAnonymous]
        [HttpGet("Synergy-report")]
        public async Task<IActionResult> SynergyReport([FromQuery] DateFilter model, string restaurantId, string revenueCenterId)
        {
            var result = await _service.OrderService.SynergyFDRev(model, restaurantId, revenueCenterId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpGet("get-by-session")]
        public async Task<IActionResult> Session(string restaurantId, string sessionId)
        {
            var result = await _service.OrderService.GetAllOrdersBySession(sessionId,restaurantId);

            return Ok(ResponseBuilder.BuildResponse(null, result));


        }

        [HttpPut("assign-to-customer")]
        public async Task<IActionResult> AssignToCustomer(string orderId, string phoneNumber)
        {
            var result = await _service.OrderService.AssignToCustomer(orderId, phoneNumber);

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

        [HttpPatch("Ready-order")]
        public async Task<IActionResult> ReadyOrder([Required]string orderId, [Required] string status)
        {
            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var updateResult = await _service.OrderService.ReadyOrder(orderId, loggedInUser, status);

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

        [HttpPatch("refund-order")]
        public async Task<IActionResult> RefundOrder([Required]string slug, RefundDto model)
        {
            var updateResult = await _service.OrderService.RefundOrder(slug, model);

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

        [HttpPatch("refund-multi-order")]
        public async Task<IActionResult> RefundMultiOrder(string restaurantId, RefundDto model)
        {
            var updateResult = await _service.OrderService.MultiRefundOrder(restaurantId, model);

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

        [HttpPatch("reconcile-date")]
        public async Task<IActionResult> Reconcile(DateTime dateTime)
        {
            var updateResult = await _service.OrderService.Reconcile(dateTime);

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

        [HttpPatch("send-to-kds")]
        public async Task<IActionResult> SendToKds(SendToKDS model)
        {
            var updateResult = await _service.OrderService.SendToKDS(model);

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

        [HttpPatch("pos-send-to-kds")]
        public async Task<IActionResult> POSSendToKds(string orderId)
        {

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var updateResult = await _service.OrderService.POSSendToKDS(orderId, loggedInUser);

            if (updateResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", updateResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                // await _service.OrderNotificationService.OrderStatusNotification(
                // updateResult.Data.CreatedById, 
                // orderId,
                // updateResult.Data.OrderStatus
                // );

                // // Option 2: Send to ALL users
                // await _service.OrderNotificationService.NotifyAllUsersOrderStatusChanged(
                // orderId,
                // updateResult.Data.OrderStatus
                // );
                return Ok(ResponseBuilder.BuildResponse(null, updateResult.Data));
            }
        }

        [HttpPatch("process-order")]
        public async Task<IActionResult> ProcessOrder(string orderId)
        {

            var loggedInUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var updateResult = await _service.OrderService.ProcessOrder(orderId, loggedInUser);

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

        [HttpPut("assign-to-driver")]
        public async Task<IActionResult> AssignToDriver(string orderId, string staffId)
        {
            var result = await _service.OrderService.AssignToDriver(orderId, staffId);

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

        [HttpPut("assign-to-ext-driver")]
        public async Task<IActionResult> AssignToExtDriver(string orderId, AddExtDriverDto staff)
        {
            var result = await _service.OrderService.AssignToExternalDriver(orderId, staff);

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
        

        [HttpDelete("delete-order")]
        public async Task<IActionResult> DeleteOrder(string orderId)
        {
            var removeResult = await _service.OrderService.RemoveOrder(orderId);

            if (removeResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", removeResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeResult.Message));
            }
        }

        [HttpDelete("delete-orders")]
        public async Task<IActionResult> DeleteOrders(string revenueCenterId, string staffId)
        {
            var removeResult = await _service.OrderService.RemoveMultiOrder(revenueCenterId, staffId);

            if (removeResult.Status != ResponseStatus.Success)
            {
                ModelState.AddModelError("Failed", removeResult.Message);
                return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
            else
            {
                return Ok(ResponseBuilder.BuildResponse(null, removeResult.Message));
            }
        }

        [HttpGet("OrderStatus")]
        public async Task<IActionResult> ListAllOrderStatus()
        {
            return Ok(ResponseBuilder.BuildResponse(null, await Task.Run(() => Enum.GetNames<DisplayOrderStatus>())));
        }
    }
}
