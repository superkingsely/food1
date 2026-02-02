using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ILoyaltyService
    {
        Task<ServiceResponseModel<List<GetLoyaltyDto>>> GetAllLoyaltyByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetLoyaltyConfigDto>>> GetAllLoyaltyConfigByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetLoyaltyConfigDto>>> GetAllLoyaltyConfigByRevCenter(string restaurantId, string revCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetLoyaltyDto>> GetLoyalty(string loyaltyId, bool trackChanges);
        Task<ServiceResponseModel<GetLoyaltyDto>> GetLoyaltyByCustomer(string restaurantId, string customerId, bool trackChanges);

        Task<ServiceResponseModel<GetLoyaltyDto>> AddLoyalty(AddLoyaltyDto loyaltyDto, bool trackChanges);
        Task<ServiceResponseModel<GetLoyaltyConfigDto>> AddLoyaltyConfig(AddLoyaltyConfigDto loyaltyDto, bool trackChanges);

        Task<ServiceResponseModel<GetLoyaltyDto>> UpdateLoyalty(string loyaltyId, UpdateLoyaltyDto model);
        Task<ServiceResponseModel<GetLoyaltyConfigDto>> UpdateLoyaltyConfig(string loyaltyConfigId, UpdateLoyaltyConfigDto model);

        Task<ServiceResponseModel<GetLoyaltyDto>> ToggleLoyalty(string loyaltyId);
        Task<ServiceResponseModel<GetLoyaltyConfigDto>> ToggleLoyaltyConfig(string loyaltyConfigId);
    }
}
