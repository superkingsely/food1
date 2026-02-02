using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IChargeTypeService
    {
        Task<ServiceResponseModel<List<GetChargeTypeDto>>> GetAllChargeTypes();
        Task<ServiceResponseModel<List<GetChargeTypeDto>>> GetAllChargeTypeByRestaurant(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetChargeTypeDto>> GetChargeType(string chargeTypeId, bool trackChanges);

        Task<ServiceResponseModel<GetChargeTypeDto>> AddChargeType(AddChargeTypeDto model, bool trackChanges);
        Task<ServiceResponseModel<GetOrderChargeDto>> ToggleChargeType(string orderChargeId);

        Task<ServiceResponseModel<GetOrderChargeDto>> UpdateChargeType(string orderChargeId, UpdateChargeTypeDto model);

        Task<ServiceResponseModel<bool>> RemoveChargeType(string chargeTypeId);

    }
}
