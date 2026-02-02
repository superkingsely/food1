using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemClassService : IItemClassService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ItemClassService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemClassDto>> AddItemClass(AddItemClassDto itemClassDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(itemClassDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemClassDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            

            var itemClassToAdd = new ItemClass()
            {
                Name = itemClassDto.Name.Trim(),
                RestaurantId = itemClassDto.RestaurantId,
                ItemCategory = itemClassDto.ItemCategory,
                StockTeam = itemClassDto.StockTeam
                //RevenueCenterId = itemClassDto.RevenueCenterId,
            };

            var revsToAdd = new List<ClassRevenueCenter>();

            foreach (var item in itemClassDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemClassDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new ClassRevenueCenter()
                {
                   ItemClassId = itemClassToAdd.Id,
                   RevenueCenterId = item.RevenueCenterId
                });

            }

            itemClassToAdd.RevenueCenters = revsToAdd;

            var itemSourcesToAdd = new List<ItemClassSource>();

            foreach (var source in itemClassDto.Sources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemClassDto>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemSourcesToAdd.Add(new ItemClassSource()
                {
                    ItemClassId = itemClassToAdd.Id,
                    SourceId = existingSource.Data.Id
                });

            }

            itemClassToAdd.Sources = itemSourcesToAdd;

            var createResult = await _repositoryManager.ItemClass
                .AddItemClass(itemClassToAdd, trackChanges);

            return new ServiceResponseModel<GetItemClassDto>()
            {
                Data = mapper.Map<GetItemClassDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetRevenueCenterDto>> AddSource(string restaurantId, List<AddItemSourceDto> sources)
        {
            var classes = await _repositoryManager.ItemClass.GetAllClassByRestaurant(restaurantId, true);

            if (classes.Data.Count <= 0)
            {
                return new ServiceResponseModel<GetRevenueCenterDto>()
                {
                    Message = "No CLasses",
                    Status = ResponseStatus.NotFound
                };
            }


            //await _repositoryManager.DeviceToken.RemoveDeviceTokens(checkForRevenueCenter.Data.DeviceTokens);

            var tokenAdd = new List<ItemClassSource> ();

            foreach(var item in classes.Data)
            {   
                foreach(var source in sources)
                {
                    tokenAdd.Add(new ItemClassSource
                        {
                            ItemClassId = item.Id,
                            SourceId = source.SourceId

                        });

                }
                

            }

            var updateResult = await _repositoryManager.ItemClassSource.AddMulti(tokenAdd, true);


            return new ServiceResponseModel<GetRevenueCenterDto>()
            {
                //Data = mapper.Map<GetRevenueCenterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllItemClass()
        {
            var itemClass = await _repositoryManager.ItemClass
                .GetAllItemClass(false);

            return new ServiceResponseModel<List<GetItemClassDto>>()
            {
                Data = mapper.Map<List<GetItemClassDto>>(itemClass.Data),
                Message = itemClass.Message,
                Status = itemClass.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemClassDto>> GetItemClass(string itemClassId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemClass.GetItemClass(itemClassId, trackChanges);

            return new ServiceResponseModel<GetItemClassDto>()
            {
                Data = mapper.Map<GetItemClassDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllItemClassByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetItemClassDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var ItemClasss = await _repositoryManager.ItemClass
                .GetAllClassByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetItemClassDto>>()
            {
                Data = mapper.Map<List<GetItemClassDto>>(ItemClasss.Data),
                Message = ItemClasss.Message,
                Status = ItemClasss.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemClassDto>>> GetAllClassByRevenueCenter(string restaurantId,string revenueCenterId, string sourceId, bool trackChanges)
        {
            var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revenueCenterId, trackChanges);
            if (revenueCenter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel <List<GetItemClassDto>>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var itemClass = await _repositoryManager.ItemClass
                .GetAllClassByRevenueCenter(restaurantId,revenueCenterId, sourceId, false);

            return new ServiceResponseModel<List<GetItemClassDto>>()
            {
                Data = mapper.Map<List<GetItemClassDto>>(itemClass.Data),
                Message = itemClass.Message,
                Status = itemClass.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemClassDto>> ToggleItemClass(string itemClassId)
        {
            var checkForItemClass = await _repositoryManager.ItemClass.GetItemClass(itemClassId, true);

            if (checkForItemClass.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemClassDto>()
                {
                    Message = "ItemClass not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemClass.Data.IsActive = !checkForItemClass.Data.IsActive;
            var updateResult = await _repositoryManager.ItemClass.UpdateItemClass(checkForItemClass.Data, true);

            return new ServiceResponseModel<GetItemClassDto>()
            {
                Data = mapper.Map<GetItemClassDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemClassDto>> UpdateItemClass(string ItemClassId, UpdateItemClassDto model)
        {
            var checkForItemClass = await _repositoryManager.ItemClass.GetItemClass(ItemClassId, true);

            if (checkForItemClass.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemClassDto>()
                {
                    Message = "ItemClass does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemClass.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItemClass.Data.Name : model.Name;
            checkForItemClass.Data.POSEnabled = model.POSEnabled;
            checkForItemClass.Data.ItemCategory = model.ItemCategory;
            checkForItemClass.Data.StockTeam = model.StockTeam;
            
            var revsToDelete = await _repositoryManager.ClassRevenueCenter.RemoveClassRevenueCenters(checkForItemClass.Data.RevenueCenters);

                var revsToAdd = new List<ClassRevenueCenter>();

                foreach(var source in model.RevenueCenters)
                {
                    var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(source.RevenueCenterId, true);
                    if (revenueCenter.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemClassDto>()
                        {
                            Message = "RevenueCenter Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    revsToAdd.Add(new ClassRevenueCenter()
                    {
                        ItemClassId = checkForItemClass.Data.Id,   
                        RevenueCenterId = source.RevenueCenterId
                    
                    });

                }
                checkForItemClass.Data.RevenueCenters = revsToAdd;

            
             var sourcesToDelete = await _repositoryManager.ItemClassSource.RemoveItemClassSources(checkForItemClass.Data.Sources);

                var sourcesToAdd = new List<ItemClassSource>();

                foreach(var source in model.Sources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemClassDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    sourcesToAdd.Add(new ItemClassSource()
                    {
                        ItemClassId = ItemClassId,   
                        SourceId = existingSource.Data.Id,
                    
                    });

                }
                checkForItemClass.Data.Sources = sourcesToAdd;


            var updateResult = await _repositoryManager.ItemClass.UpdateItemClass(checkForItemClass.Data, true);


            return new ServiceResponseModel<GetItemClassDto>()
            {
                Data = mapper.Map<GetItemClassDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
