using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IOrderChargeRepository
    {
        Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderCharge(bool trackChanges);
        Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesByRevCenter(string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<OrderCharge>>> GetActiveOrderChargesByRevCenter(string restaurantId, string revCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<OrderCharge>>> WhatsappActiveChargesByRevCenter(string restaurantId, string revCenterId, string sourceId, string serviceType, bool trackChanges);
        Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesBySource(string restaurantId, string revCenterId, string sourceId, bool trackChanges);

        Task<ServiceResponseModel<OrderCharge>> AddOrderCharge(OrderCharge orderCharge, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveOrderCharge(OrderCharge orderCharge);

        Task<ServiceResponseModel<OrderCharge>> GetOrderCharge(string orderChargeId, bool trackChanges);

        Task<ServiceResponseModel<OrderCharge>> UpdateOrderCharge(OrderCharge newOrderCharge, bool trackChanges);


    }
}
