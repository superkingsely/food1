using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ICustomChannelService
    {
        Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllCustomChannel();
        Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllChannelsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetCustomChannelDto>>> GetAllChannelsByRevenueCenter(string restaurantId, string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetCustomChannelDto>> GetCustomChannel(string customChannelId, bool trackChanges);

        Task<ServiceResponseModel<GetCustomChannelDto>> AddCustomChannel(AddCustomChannelDto customChannelDto, bool trackChanges);

        Task<ServiceResponseModel<GetCustomChannelDto>> UpdateCustomChannel(string customChannelId, UpdateCustomChannelDto model);

        Task<ServiceResponseModel<GetCustomChannelDto>> ToggleCustomChannel(string customChannelId);
    }
}
