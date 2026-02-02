using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ILoyaltyConfigRepository
    {
        Task<ServiceResponseModel<List<LoyaltyConfig>>> GetAllLoyaltyConfigByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<LoyaltyConfig>>> GetValidLoyaltyConfigByRes(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<LoyaltyConfig>>> GetAllLoyaltyConfigByRevCenter(string restaurantId, string revCenterId, bool trackChanges);

        Task<ServiceResponseModel<LoyaltyConfig>> AddLoyaltyConfig(LoyaltyConfig loyaltyConfig, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveLoyaltyConfig(LoyaltyConfig loyaltyConfig);

        Task<ServiceResponseModel<LoyaltyConfig>> GetLoyaltyConfig(string loyaltyConfigId, bool trackChanges);

        Task<ServiceResponseModel<LoyaltyConfig>> UpdateLoyaltyConfig(LoyaltyConfig newLoyaltyConfig, bool trackChanges);
    }
}
