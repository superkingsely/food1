using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface IPriceListRepository
    {
        IQueryable<PriceList> ListAllPriceList(bool trackChanges);
        Task<ServiceResponseModel<List<PriceList>>> GetAllPriceLists(bool trackChanges);
        Task<ServiceResponseModel<List<PriceList>>> GetAllPriceListsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<PriceList>>> GetAllSelectable(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<PriceList>> AddPriceList(PriceList priceList, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemovePriceList(PriceList priceList);

        Task<ServiceResponseModel<PriceList>> GetPriceList(string priceListId, bool trackChanges);

        Task<ServiceResponseModel<PriceList>> UpdatePriceList(PriceList priceList, bool trackChanges);
    }
}
