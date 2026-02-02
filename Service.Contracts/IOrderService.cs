using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Entities.DataTransferObjects.Integrations.PayStack;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IOrderService
    {
        Task<ServiceResponseModel<GetOrderDto>> OrderPayment(string orderId, OrderPaymentDto model);
        Task<ServiceResponseModel<GetOrderDto>> WebOrderPayment(string orderId);
        Task<ServiceResponseModel<GetOrderDto>> WhatsappOrderPayment(string orderId);

        
        //Task<GetOrderAmountDto> GetOrderAmount(string staffId, string revenueCenterId );
        Task<GetOrderAmountDto> GetOrderAmount(string staffId);
        Task<GetOrderAmountDto> GetOrderAmountQuickService(string staffId);
        Task<GetOrderChannelAmountDto> GetOrderAmountByChannel(string staffId, string revenueCenterId);
        Task<GetOrderAmountDto> GetSales(string restaurantId);
        Task<GetOrderAmountDto> GetDailySales(string restaurantId);
        Task<GetOrderAmountDto> GetRevenueByRes(DateFilter model, string restaurantId);
        Task<GetOrderAmountDto> ZenbedRev(DateFilter model, string restaurantId);
        Task<RevenueReportDto> RevenueReport(DateFilter model, string restaurantId, string revenueCenterId);
        Task<GetOrderAmountDto> SynergyFDRev(DateFilter model, string restaurantId, string revCenterId);


        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrders();
        Task<GetOrderAmountDto> GetOrderAmountFilter(DateFilter model, string staffId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllReadyOrders(string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetNonReadyOrders(string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<List<GetOrderDto>>> FireStoreOrders(FireStoreOrders orders);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByTableId(string revenueCenterId, string tableId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByStaff(DateTimeFilter model, string staffId);
        Task<ServiceResponseModel<List<GetOrderDto>>> POSGetOrdersByStaff(DateFilter model, string staffId);
        Task<ServiceResponseModel<List<GetWebOrderDto>>> GetOrdersByCustomer(DateFilter model, string customerId, int page, int perPage);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByNumber(DateFilter model, string restaurantId,string phoneNumber);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetOrdersByMember(DateFilter model, string restaurantId, string memberId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetSynergyMemberOrders(DateFilter model, string restaurantId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByRevCenter(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllOrdersBySession(string sessionId, string restaurantId);
        Task<ServiceResponseModel<List<GetSimplifiedOrderDto>>> GetUnpaidOrders(string revenueCenterId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetUnpaidOrdersByRev(string revenueCenterId);
        Task<ServiceResponseModel<List<GetOrderDto>>> GetUnpaidOrderByRestaurant(string restaurantId);
        Task<ServiceResponseModel<List<GetSimplifiedOrderDto>>> GetUnpaidOrdersByStaff(string revenueCenterId, string staffId);
        Task<ServiceResponseModel<List<GetWebOrderDto>>> GetPaidWebOrders(string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<List<GetWebOrderDto>>> GetOnlineOrders(DateFilter model, string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<GetOrderDto>> GetOrder(string orderId, bool trackChanges);
        Task<ServiceResponseModel<GetKdsOrderDto>> GetKdsOrderBySlug(string slug, bool trackChanges);
        Task<ServiceResponseModel<GetOrderDto>> GetOrderBySlug(string slug, bool trackChanges);
        Task<ServiceResponseModel<List<GetKdsOrderDto>>> KdsOrders(string restaurantId, string revCenterId);
        Task<ServiceResponseModel<List<GetKdsOrderDto>>> DailyOrders(string restaurantId, string revCenterId);
        Task<ServiceResponseModel<List<GetKdsOrderDto>>> SearchBySlug(string restaurantId, string revenueCenterId, string slug, bool trackChanges);
        
        Task<ServiceResponseModel<GetOrderDto>> AddOrder(AddOrderDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetOrderDto>> OrderNoSession(AddOrderDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<PayStackOrderResponse>> WebOrder(WebOrderDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<PayStackOrderResponse>> WhatsappOrder(WhatsappOrderDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetWebOrderDto>> CallCenterOrder(WebOrderDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<InitializeFlwTransactionResponse>> SynergyOrder(WebOrderDto orderDto, bool trackChanges, CancellationToken token);
        //Task<ServiceResponseModel<GetOrderDto>> AddMultipleOrders(List<AddOrderDto> orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetOrderDto>> AddOfflineOrders(List<AddOfflineOrderDto> orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemOrderDto>> AddItemToOrder(AddOrderItemDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemOrderDto>>> AddItemsToOrder(string orderId, List<AddOrderItemDto> orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemOrderDto>> AddItemPackageToOrder(AddOrderItemDto orderDto, bool trackChanges);
        Task<ServiceResponseModel<GetItemOrderDto>> AddItemParentToOrder(AddOrderItemDto orderDto, bool trackChanges);

        Task<ServiceResponseModel<GetItemOrderDto>> AdjustQuantity(string itemOrderId, int adjustQuantity, decimal itemAmount);
        Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemsFromOrder(string itemOrderId, RemoveItemFromOrderDto model);
        Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemFromOrder(string itemOrderId, string itemId, string itemParentId, string itemPackageId, string itemRecipeId);
        Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemPackageFromOrder(string itemOrderId);
        Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemParentFromOrder(string itemOrderId);
        Task<ServiceResponseModel<GetItemOrderDto>> RemoveItemRecipeFromOrder(string itemOrderId);

        Task<ServiceResponseModel<GetOrderDto>> UpdateOrder(string orderId, UpdateOrderDto model);
        Task<ServiceResponseModel<GetOrderDto>> AssignMember(string orderId, string phoneNumber);
        Task<ServiceResponseModel<FoodeaseOrderBookingResponseDto>> AssignToBooking(string orderId,string memberId, string phoneNumber, CancellationToken token);
        Task<ServiceResponseModel<GetOrderDto>> AssignToCustomer(string orderId,string phoneNumber);

        Task<ServiceResponseModel<GetOrderDto>> VoidOrder(VoidOrder model);
        Task<ServiceResponseModel<GetOrderDto>> VoidMultiOrder(string restaurantId, VoidOrder model);
        Task<ServiceResponseModel<GetOrderDto>> ReadyOrder(string orderId, string staffId, string status);
        Task<ServiceResponseModel<GetOrderDto>> SendToKDS(SendToKDS model);
        Task<ServiceResponseModel<GetOrderDto>> POSSendToKDS(string orderId, string staffId);
        Task<ServiceResponseModel<GetKdsOrderDto>> AssignToDriver(string orderId, string staffId);
        Task<ServiceResponseModel<GetKdsOrderDto>> AssignToExternalDriver(string orderId, AddExtDriverDto staff);
        Task<ServiceResponseModel<GetOrderDto>> ProcessOrder(string orderId, string staffId);

        Task<ServiceResponseModel<GetOrderDto>> RefundOrder(string slug, RefundDto model);
        Task<ServiceResponseModel<List<GetRefundDto>>> GetRefundOrders(DateFilter model,string restaurantId, string revenueCenterId);
        Task<ServiceResponseModel<GetOrderDto>> TransferOrderToTable(string orderId, TransferOrderDto model, bool trackChanges);
        Task<ServiceResponseModel<GetOrderDto>> SplitOrder(string orderId, SplitOrderDto model, bool trackChanges);
        Task<ServiceResponseModel<GetOrderDto>> MergeOrder(string orderId, MergeOrderDto model, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveOrder(string orderId);
        // Task<ServiceResponseModel<bool>> RemoveMultiOrder(string restaurantId);
        Task<ServiceResponseModel<bool>> RemoveMultiOrder(string revenueCenterId, string staffId);

        Task<ServiceResponseModel<List<GetOrderDto>>> GetAllRefund(DateFilter model,string restaurantId, string revenueCenterId);

        Task<bool> CompleteTrans(string transId, string reference, bool trackChanges);

        //Refund Multi Stock 
        Task<ServiceResponseModel<GetOrderDto>> MultiRefundOrder(string restaurantId, RefundDto model);

        Task<ServiceResponseModel<GetOrderDto>> Reconcile(DateTime dateTime);
    }

}
