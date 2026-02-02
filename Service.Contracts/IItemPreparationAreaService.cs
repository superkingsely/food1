using Entities.DataTransferObjects;

namespace Service.Contracts
{
    public interface IItemPreparationAreaService
    {
        Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllPreparationAreas();
        Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllItemPreparationAreasByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemPreparationAreaDto>>> GetAllItemPreparationAreasByRevenueCenter(string revenueCenterId, bool trackChanges);

        Task<ServiceResponseModel<GetItemPreparationAreaDto>> GetItemPreparationArea(string itemPreparationAreaId, bool trackChanges);

        Task<ServiceResponseModel<GetItemPreparationAreaDto>> AddItemPreparationArea(AddItemPreparationAreaDto model, bool trackChanges);

        Task<ServiceResponseModel<GetItemPreparationAreaDto>> UpdateItemPreparationArea(string itempreparationAreaId, UpdateItemPreparationAreaDto model);

        Task<ServiceResponseModel<GetItemPreparationAreaDto>> ToggleItemPrepArea(string itemPrepAreaId);

        Task<ServiceResponseModel<bool>> RemoveItemPreparationArea(string itemPreparationAreaId);
    }
}
