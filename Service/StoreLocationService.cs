using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class StoreLocationService : IStoreLocationService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public StoreLocationService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetStoreLocationDto>> AddStoreLocation(AddStoreLocationDto locationDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(locationDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStoreLocationDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(locationDto.RevenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStoreLocationDto>()
                {
                    Message = "Revenue Center Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var storeLocationToAdd = new StoreLocation()
            {
                Name = locationDto.Name.Trim(),
                Description = locationDto.Description.Trim(),
                // PhoneNumber = locationDto.PhoneNumber,
                // Email = locationDto.Email,
                Location = locationDto.Location,
                Address = locationDto.Address,
                RestaurantId = locationDto.RestaurantId,
                RevenueCenterId = locationDto.RevenueCenterId,
                IsPrimary = locationDto.IsPrimary,
                IsWarehouse = locationDto.IsWarehouse
                
            };

            var createResult = await _repositoryManager.StoreLocation
                .AddStoreLocation(storeLocationToAdd, trackChanges);

            return new ServiceResponseModel<GetStoreLocationDto>()
            {
                Data = mapper.Map<GetStoreLocationDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

         public async Task<bool> CreateItemInPrimaryLocation(string itemId, double quantity, string unitOfMeasurementId, string restaurantId, bool trackChanges)
        {
            var primaryStoreLocation = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.IsPrimary && c.RestaurantId == restaurantId);
            if(primaryStoreLocation == null)
            {
                return false;
            }

            var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
            .FirstOrDefaultAsync(c => c.StoreLocationId == primaryStoreLocation.Id && c.ItemId == itemId);
            if (itemStoreLocation is null)
            {
                var itemStoreLocationToAdd = new ItemStoreLocation()
                {
                    AvailableQuantity = quantity, 
                    StoreLocationId = primaryStoreLocation.Id, 
                    ItemId = itemId, 
                    UnitOfMeasurementId = unitOfMeasurementId, 
                    RestaurantId = restaurantId
                };

                var createResult = await _repositoryManager.ItemStoreLocation
                .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);
                if (createResult.Status == ResponseStatus.Success)
                {
                    return true;
                }
                else
                {
                    return false;
                }

               
            }
            else
            {
                itemStoreLocation.AvailableQuantity += quantity;

                var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                if (updateResult.Status == ResponseStatus.Success)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }

        public async Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocations()
        {
            var storeLocation = await _repositoryManager.StoreLocation
                .GetAllStoreLocations(false);

            return new ServiceResponseModel<List<GetStoreLocationDto>>()
            {
                Data = mapper.Map<List<GetStoreLocationDto>>(storeLocation.Data),
                Message = storeLocation.Message,
                Status = storeLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocationsByRestaurant(string restaurantId)
        {
            var res = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, false);
            if (res.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetStoreLocationDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            bool IsActive = res.Data.RestaurantSetting.ShowInActive;
            var storeLocation = await _repositoryManager.StoreLocation
                .GetAllStoreLocationsByRestaurant(restaurantId, IsActive, false);

            return new ServiceResponseModel<List<GetStoreLocationDto>>()
            {
                Data = mapper.Map<List<GetStoreLocationDto>>(storeLocation.Data),
                Message = storeLocation.Message,
                Status = storeLocation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetStoreLocationDto>>> GetAllStoreLocationsByRevCenter(string revCenterId)
        {
            var storeLocation = await _repositoryManager.StoreLocation
                .GetAllStoreLocationsByRev(revCenterId, false);

            return new ServiceResponseModel<List<GetStoreLocationDto>>()
            {
                Data = mapper.Map<List<GetStoreLocationDto>>(storeLocation.Data),
                Message = storeLocation.Message,
                Status = storeLocation.Status
            };
        }

        public async Task<ServiceResponseModel<GetStoreLocationDto>> GetStoreLocation(string storeLocationId, bool trackChanges)
        {
            var result = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, trackChanges);

            return new ServiceResponseModel<GetStoreLocationDto>()
            {
                Data = mapper.Map<GetStoreLocationDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetStoreLocationDto>> ToggleStoreLocation(string storeLocationId)
        {
            var checkForStoreLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, true);

            if (checkForStoreLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStoreLocationDto>()
                {
                    Message = "StoreLocation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStoreLocation.Data.IsActive = !checkForStoreLocation.Data.IsActive;
            var updateResult = await _repositoryManager.StoreLocation.UpdateStoreLocation(checkForStoreLocation.Data, true);

            return new ServiceResponseModel<GetStoreLocationDto>()
            {
                Data = mapper.Map<GetStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetStoreLocationDto>> UpdateStoreLocation(string storeLocationId, UpdateStoreLocationDto model)
        {
            var checkForStoreLocation = await _repositoryManager.StoreLocation.GetStoreLocation(storeLocationId, true);

            if (checkForStoreLocation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetStoreLocationDto>()
                {
                    Message = "StoreLocation does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForStoreLocation.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForStoreLocation.Data.Name : model.Name;
            checkForStoreLocation.Data.Description = String.IsNullOrWhiteSpace(model.Description) ? checkForStoreLocation.Data.Description : model.Description;
            // checkForStoreLocation.Data.PhoneNumber = String.IsNullOrWhiteSpace(model.PhoneNumber) ? checkForStoreLocation.Data.PhoneNumber : model.PhoneNumber;
            // checkForStoreLocation.Data.Email = String.IsNullOrWhiteSpace(model.Email) ? checkForStoreLocation.Data.Email : model.Email;
            checkForStoreLocation.Data.Location = String.IsNullOrWhiteSpace(model.Location) ? checkForStoreLocation.Data.Location : model.Location;
            checkForStoreLocation.Data.Address = String.IsNullOrWhiteSpace(model.Address) ? checkForStoreLocation.Data.Address : model.Address;
            checkForStoreLocation.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForStoreLocation.Data.RevenueCenterId : model.RevenueCenterId;
            checkForStoreLocation.Data.IsPrimary = model.IsPrimary;
            checkForStoreLocation.Data.IsWarehouse = model.IsWarehouse;

            // var location = _repositoryManager.StoreLocation.ListStoreLocation(true)
            // .Where(c => c.RevenueCenterId == model.RevenueCenterId);

            // if (location.Any(c => c.IsPrimary == true) && model.IsPrimary == true && checkForStoreLocation.Data.IsPrimary == false)
            // {
            //     return new ServiceResponseModel<GetStoreLocationDto>()
            //     {
            //         Message = "Revenue Center Already Has A Primary Store Location",
            //         Status = ResponseStatus.NotFound
            //     };
            // }


            var updateResult = await _repositoryManager.StoreLocation.UpdateStoreLocation(checkForStoreLocation.Data, true);


            return new ServiceResponseModel<GetStoreLocationDto>()
            {
                Data = mapper.Map<GetStoreLocationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
