using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IOrderRepository
    {
        Task<ServiceResponseModel<List<Order>>> GetAllOrders(bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllOrdersByPhone(DateFilter model, string restaurantId, string phoneNumber, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllOrdersByMember(DateFilter model, string restaurantId, string memberId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetSynergyMemberOrders(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllOrdersByStaff(DateTimeFilter model, string staffId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> POSGetAllOrdersByStaff(DateFilter model, string staffId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> KdsOrders(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> DailyOrders(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllOrdersByCustomer(DateFilter model, string phoneNumber, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllPaidWebOrders(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllOnlineOrders(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        IQueryable <Order> GetDailyAmount(string staffId, string revenueCenterId, bool trackChanges);
        IQueryable <Order> GetDailyBar(string staffId,bool trackChanges, bool isAdmin, string restaurantId);
        IQueryable <Order> GetDailyBarFilter(DateFilter model, string staffId, bool trackChanges, bool isAdmin, string restaurantId);
        IQueryable <Order> POSReport(DateFilter model, string staffId, string revenueCenterId, bool trackChanges);
        //Task<ServiceResponseModel<Order>> GetAllOrdersForChannel(string staffId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> ListAllOrdersByTableId(string tableId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> ListAllOrdersByRevCenter(string revenueCenterId, bool trackChanges);
        //Task<ServiceResponseModel<List<Order>>> KdsSearch(string restaurantId, string revenueCenterId, bool trackChanges);
        IQueryable<Order> KdsSearch(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllReadyOrders(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetNonReadyOrders(string restaurantId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrders(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrdersByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrdersByStaff(string revenueCenterId, string staffId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> GetAllPaidOrders(string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<Order>>> PayoutOrders(string resId, string revenueCenterId, bool trackChanges);
        Task<ServiceResponseModel<Order>>RestaurantInvoice(string restaurantId, bool trackChanges);
        IQueryable<Order> ByRestaurant(string restaurantId, bool trackChanges);
        IQueryable<Order> RevenueReport(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges);
        IQueryable<Order> DailyByRestaurant(string restaurantId, bool trackChanges);
        IQueryable<Order> Revenue(DateFilter model, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Order>> AddOrder(Order order, bool trackChanges);
        Task<ServiceResponseModel<Order>> AddMultipleOrders(List<Order> tables, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveOrder(Order order);
        Task<ServiceResponseModel<bool>> RemoveOrders(List<Order> orders);

        Task<ServiceResponseModel<Order>> GetByTransaction(string transactionId, bool trackChanges);
        Task<ServiceResponseModel<Order>> GetByEmail(string email, bool trackChanges);
        Task<ServiceResponseModel<Order>> GetOrder(string orderId, bool trackChanges);
        Task<ServiceResponseModel<Order>> GetOrderBySlug(string slug, bool trackChanges);
        Task<ServiceResponseModel<Order>> Void(string orderId, bool trackChanges);

        Task<ServiceResponseModel<Order>> UpdateOrder(Order newOrder, bool trackChanges);
        Task<ServiceResponseModel<Order>> UpdateOrders(List<Order> newOrder);

        IQueryable<Order> SalesByIndividualReport (string restaurantId, bool trackChanges);
        IQueryable<Order> RefundOrders (DateFilter model,string restaurantId, string revenueCenterId, bool trackChanges);
        IQueryable<Order> OrdersByTable(string restaurantId, bool trackChanges);
        IQueryable<Order> OrderSessions (string restaurantId, bool trackChanges);
        
        Task<Order> CodeExists(string code);

        public IQueryable<Order> ListAllSales(bool trackChanges);
    }
}
