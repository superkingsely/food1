using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IChargeTypeRepository
    {
        Task<ServiceResponseModel<List<ChargeType>>> GetAllChargeTypes(bool trackChanges);
        Task<ServiceResponseModel<List<ChargeType>>> GetAllchargeTypesByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<ChargeType>> AddChargeType(ChargeType chargeType, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveChargeType(ChargeType chargeType);

        Task<ServiceResponseModel<ChargeType>> GetChargeType(string chargeTypeId, bool trackChanges);

        Task<ServiceResponseModel<ChargeType>> UpdateChargeType(ChargeType chargeType, bool trackChanges);
    }
}
