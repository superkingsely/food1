using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ICustomChannelRepository
    {
        Task<ServiceResponseModel<List<CustomChannel>>> GetAllCustomChannel(bool trackChanges);
        Task<ServiceResponseModel<List<CustomChannel>>> GetAllChannelsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<CustomChannel>>> GetAllChannelsByRevenueCenter(string restaurantId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<CustomChannel>> AddCustomChannel(CustomChannel CustomChannel, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveCustomChannel(CustomChannel CustomChannel);
        Task<ServiceResponseModel<bool>> RemoveCustomChannels(List<CustomChannel> customChannel);

        Task<ServiceResponseModel<CustomChannel>> GetCustomChannel(string CustomChannelId, bool trackChanges);

        Task<ServiceResponseModel<CustomChannel>> UpdateCustomChannel(CustomChannel newCustomChannel, bool trackChanges);
    }
}
