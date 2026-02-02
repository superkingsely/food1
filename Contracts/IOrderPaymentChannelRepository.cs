using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IOrderPaymentChannelRepository
    {
        Task<ServiceResponseModel<List<OrderPaymentChannel>>> GetAllOrderPaymentChannel(bool trackChanges);
        IQueryable<OrderPaymentChannel> ListAllChannels(bool trackChanges);

        Task<ServiceResponseModel<OrderPaymentChannel>> AddOrderPaymentChannel(OrderPaymentChannel orderPaymentChannel, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveOrderPaymentChannel(OrderPaymentChannel orderPaymentChannel);
        Task<ServiceResponseModel<bool>> RemoveOrderPaymentChannels(List<OrderPaymentChannel> channels);

        Task<ServiceResponseModel<OrderPaymentChannel>> GetOrderPaymentChannel(string orderPaymentChannelId, bool trackChanges);

        Task<ServiceResponseModel<OrderPaymentChannel>> UpdateOrderPaymentChannel(OrderPaymentChannel newOrderPaymentChannel, bool trackChanges);


    }
}
