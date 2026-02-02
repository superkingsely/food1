using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IStoreLocationService
    {
        Task<bool> CreateItemInPrimaryLocation(string itemId, double quantity, string unitOfMeasurementId, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocations();
        Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocationsByRestaurant(string restaurantId);

        Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocationsByRevCenter(string revCenterId);

        Task<ServiceResponseModel<GetStoreLocationDto>> GetStoreLocation(string storeLocationId, bool trackChanges);

        Task<ServiceResponseModel<GetStoreLocationDto>> AddStoreLocation(AddStoreLocationDto storeLocationDto, bool trackChanges);

        Task<ServiceResponseModel<GetStoreLocationDto>> UpdateStoreLocation(string storeLocationId, UpdateStoreLocationDto model);

        Task<ServiceResponseModel<GetStoreLocationDto>> ToggleStoreLocation(string storeLocationId);
    }
}
