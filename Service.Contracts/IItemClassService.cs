using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IItemClassService
    {
        Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllItemClass();
        Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllItemClassByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllClassByRevenueCenter(string restaurantId,string revenueCenterId, string sourceId, bool trackChanges);
        Task<ServiceResponseModel<GetRevenueCenterDto>> AddSource(string restaurantId, List<AddItemSourceDto> sources);

        Task<ServiceResponseModel<GetItemClassDto>> GetItemClass(string itemClassId, bool trackChanges);

        Task<ServiceResponseModel<GetItemClassDto>> AddItemClass(AddItemClassDto itemClassDto, bool trackChanges);

        Task<ServiceResponseModel<GetItemClassDto>> UpdateItemClass(string itemClassId, UpdateItemClassDto model);

        Task<ServiceResponseModel<GetItemClassDto>> ToggleItemClass(string itemClassId);
    }
}
