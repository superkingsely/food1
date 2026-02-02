using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ILoyaltyRepository
    {
        Task<ServiceResponseModel<List<Loyalty>>> GetAllLoyaltyByRes(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Loyalty>> AddLoyalty(Loyalty loyalty, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveLoyalty(Loyalty loyalty);

        Task<ServiceResponseModel<Loyalty>> GetLoyalty(string loyaltyId, bool trackChanges);
        Task<ServiceResponseModel<Loyalty>> GetLoyaltyByCustomer(string customerId, string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Loyalty>> UpdateLoyalty(Loyalty newLoyalty, bool trackChanges);
    }
}
