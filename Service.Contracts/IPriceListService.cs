using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPriceListService
    {
       
        Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllPriceLists();
        Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllPriceListsByRestaurant(string restaurantId);
        Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllSelectable(string restaurantId);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountItems(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountPackages(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetNonDiscountParents(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountItems(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountPackages(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetNonDiscItemDto>>> GetAllDiscountParents(string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetDiscountItemDto>>> WebDiscountItems(string sourceId, string restaurantId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetDiscountItemDto>>> WhatsappDiscountItems(string sourceId, string restaurantId, string revCenterId, List<string> itemIds, bool trackChanges);
        Task<ServiceResponseModel<List<GetDiscountItemPackageDto>>> GetWebDiscountPackages(string restaurantId, string revCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<List<GetDiscountItemParentDto>>> GetWebDiscountParents(string restaurantId, string sourceId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemDtoV2>>> GetAllItemsByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemPackageDto>>> GetAllPackagesByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges);
        Task<ServiceResponseModel<List<GetSimplifiedItemParentDto>>> GetAllParentsByPriceList(string restaurantId, string priceListId, string revCenterId, bool trackChanges);

        //Task<ServiceResponseModel<List<GetPriceListDto>>> GetAllPriceListsByRevCenter(string revCenterId);

        Task<ServiceResponseModel<GetPriceListDto>> GetPriceList(string priceListId, bool trackChanges);

        Task<ServiceResponseModel<GetPriceListDto>> AddPriceList(AddPriceListDto priceListDto, bool trackChanges);

        Task<ServiceResponseModel<GetPriceListDto>> UpdatePriceList(string priceListId, UpdatePriceListDto model);

        Task<ServiceResponseModel<GetPriceListDto>> TogglePriceList(string priceListId);
    }
}
