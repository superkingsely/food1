using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class TransformationService : ITransformationService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public TransformationService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> AddTransformation(CreateTransformationDto takeDto, bool trackChanges)
        {

            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(takeDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var location = await _repositoryManager.StoreLocation.GetStoreLocation(takeDto.StoreLocationId, trackChanges);
            if (location.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Store Location Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var user = await _repositoryManager.Staff.GetStaff(takeDto.UserId, trackChanges);
            if (user.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Staff Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var itemCheck = await _repositoryManager.Item.GetItem(takeDto.RecipeId, trackChanges);
             if (itemCheck.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Item Not Found",
                    Status = ResponseStatus.NotFound
                };
            }

            var count = _repositoryManager.Transformation.ListAllTransformation(trackChanges)
            .Where(c => c.RestaurantId == takeDto.RestaurantId)
            .Count();



            // var checkExistingTransformation = await _repositoryManager.Transformation.ListAllTransformation(trackChanges)
            //     .AnyAsync(c => c.RestaurantId == takeDto.RestaurantId 
            //     && c.Status == TransformationStatus.Pending);

            //     if (checkExistingTransformation)
            //     {
            //         return new ServiceResponseModel<GetTransformationDto>()
            //         {
            //             Message = "You Have A Pending Transformation",
            //             Status = ResponseStatus.NotFound
            //         };
            //     }

            var transformationToAdd = new Transformation()
            {
                RestaurantId = takeDto.RestaurantId,
                StoreLocationId = takeDto.StoreLocationId,
                UserId = takeDto.UserId,
                Cost = takeDto.Cost,
                RecipeId = takeDto.RecipeId,
                RevenueCenterId = takeDto.RevenueCenterId,
                QuantityTransformed = takeDto.QuantityTransformed,
                UnitOfMeasurementId = takeDto.UnitOfMeasurementId,
                WasteQuantity = takeDto.WasteQuantity,
                TRID = $"TR-{restaurant.Data.Code}-{DateTime.UtcNow.ToString("ddMMyy")}{string.Format("{0:0000}", ++count)}",
                Status = TransStatus.Draft.ToString()

            };

            var itemToAdd = new List<ItemTransformation>();

                foreach(var item in takeDto.Items)
                {
                    var itemStore = await _repositoryManager.Item.GetItem(item.ItemId, true);
                    if (itemStore.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {
                            Message = "Item Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var inStock = await _repositoryManager.ItemStoreLocation.GetByItemId(takeDto.StoreLocationId, item.ItemId,  true);
                    if (inStock.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {  
                            Message = $"Item {itemStore.Data.Name} is not Available In Store Location {location.Data.Name}",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    if (inStock.Data.AvailableQuantity < item.Quantity)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {  
                            Message = $"Insufficient Stock For Item {itemStore.Data.Name} In Store Location {location.Data.Name}",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                    if (uOM.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {
                            Message = "Unit Of Measurement Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemToAdd.Add(new ItemTransformation()
                    {
                        //ItemStoreId = item.ItemStoreId,
                        ItemId = item.ItemId,
                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                        CostPer = item.CostPer,
                        Quantity = item.Quantity,
                        TransformationId = transformationToAdd.Id,
                        Waste = item.Waste
                       
                    
                    });

                }

                transformationToAdd.Items = itemToAdd;



            var createResult = await _repositoryManager.Transformation
                .AddTransformation(transformationToAdd, trackChanges);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApproveTransformation, RestaurantId = transformationToAdd.RestaurantId, UserId = transformationToAdd.UserId, TransformationId = transformationToAdd.Id }, true);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }


        public async Task<ServiceResponseModel<List<GetTransformationDto>>> GetAllTransformations()
        {
            var transformation = await _repositoryManager.Transformation
                .GetAllTransformations(false);

            return new ServiceResponseModel<List<GetTransformationDto>>()
            {
                Data = mapper.Map<List<GetTransformationDto>>(transformation.Data),
                Message = transformation.Message,
                Status = transformation.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTransformationDto>>> GetAllTransformationsByRestaurant(DateFilter model, string restaurantId)
        {
            var transformation = await _repositoryManager.Transformation
                .GetAllTransformationsByRestaurant(model, restaurantId, false);

            return new ServiceResponseModel<List<GetTransformationDto>>()
            {
                Data = mapper.Map<List<GetTransformationDto>>(transformation.Data),
                Message = transformation.Message,
                Status = transformation.Status
            };
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> GetTransformation(string transformationId, bool trackChanges)
        {
            var result = await _repositoryManager.Transformation.GetTransformation(transformationId, trackChanges);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> ToggleTransformation(string transformationId)
        {
            var checkForTransformation = await _repositoryManager.Transformation.GetTransformation(transformationId, true);

            if (checkForTransformation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Transformation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTransformation.Data.IsActive = !checkForTransformation.Data.IsActive;
            var updateResult = await _repositoryManager.Transformation.UpdateTransformation(checkForTransformation.Data, true);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> AcceptTransformation(string transformationId, string userId)
        {
            var checkForTransformation = await _repositoryManager.Transformation.GetTransformation(transformationId, true);

            if (checkForTransformation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Transformation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForTransformation.Data.Status != TransStatus.Pending.ToString())
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Only Pending Transformation Can be Completed",
                    Status = ResponseStatus.NotFound
                };
            }

            var user = await _repositoryManager.Staff.GetStaff(userId, true);

            if(user.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "User not found",
                    Status = ResponseStatus.NotFound
                };
                
            }

            checkForTransformation.Data.Status = TransStatus.Completed.ToString();
            checkForTransformation.Data.DateAccepted = DateTime.UtcNow;
            checkForTransformation.Data.ApprovedById = userId;

            var updateResult = await _repositoryManager.Transformation.UpdateTransformation(checkForTransformation.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.ApproveTransformation, RestaurantId = checkForTransformation.Data.RestaurantId, UserId = userId, TransformationId = checkForTransformation.Data.Id }, true);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> RejectTransformation(string transformationId, string userId)
        {
            var checkForTransformation = await _repositoryManager.Transformation.GetTransformation(transformationId, true);

            if (checkForTransformation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Transformation not found",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForTransformation.Data.Status != TransStatus.Pending.ToString())
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Only Pending Transformation Can be Rejected",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTransformation.Data.Status = TransStatus.Rejected.ToString();
            checkForTransformation.Data.DateAccepted = DateTime.UtcNow;
            var updateResult = await _repositoryManager.Transformation.UpdateTransformation(checkForTransformation.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.RejectTransformation, UserId = userId, RestaurantId = checkForTransformation.Data.RestaurantId, TransformationId = checkForTransformation.Data.Id }, true);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTransformationDto>> UpdateTransformation(string transformationId, UpdateTransformationDto model)
        {
            var checkForTransformation = await _repositoryManager.Transformation.GetTransformation(transformationId, true);

            if (checkForTransformation.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Transformation does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            if (checkForTransformation.Data.Status != TransStatus.Draft.ToString())
            {
                return new ServiceResponseModel<GetTransformationDto>()
                {
                    Message = "Only Pending Transformation Can be Updated",
                    Status = ResponseStatus.NotFound
                };
            }

          
            checkForTransformation.Data.Cost = model.Cost;
            checkForTransformation.Data.Status = TransStatus.Pending.ToString();

            var resetitems = await _repositoryManager.ItemTransformation.RemoveItemTransformations(checkForTransformation.Data.Items);

            var itemToAdd = new List<ItemTransformation>();

                foreach(var item in model.Items)
                {
                    var itemStore = await _repositoryManager.Item.GetItem(item.ItemId, true);
                    if (itemStore.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {
                            Message = "Item Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var inStock = await _repositoryManager.ItemStoreLocation.GetByItemId(checkForTransformation.Data.StoreLocationId, item.ItemId, true);
                    if (inStock.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {  
                            Message = $"Item {itemStore.Data.Name} is not Available In Store Location {checkForTransformation.Data.StoreLocation.Name}",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    if (inStock.Data.AvailableQuantity < item.Quantity)
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {  
                            Message = $"Insufficient Stock For Item {itemStore.Data.Name} In Store Location {checkForTransformation.Data.StoreLocation.Name}",
                            Status = ResponseStatus.NotFound
                        };
                    };

                    var uOM = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(item.UnitOfMeasurementId, true);
                    if (uOM.Status == ResponseStatus.NotFound )
                    {
                        return new ServiceResponseModel<GetTransformationDto>()
                        {
                            Message = "Unit Of Measurement Not Found",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    itemToAdd.Add(new ItemTransformation()
                    {
                        //ItemStoreId = item.ItemStoreId,
                        ItemId = item.ItemId,
                        UnitOfMeasurementId = item.UnitOfMeasurementId,
                        TransformationId = checkForTransformation.Data.Id,
                        Waste = item.Waste,
                        Quantity = item.Quantity,
                        CostPer = item.CostPer
                    
                    });

                }
            
            checkForTransformation.Data.Items = itemToAdd;
            

            var updateResult = await _repositoryManager.Transformation.UpdateTransformation(checkForTransformation.Data, true);

            await _repositoryManager.StockLog.AddStockLog(new StockLog() { Activity = StockActions.UpdateTransformation, RestaurantId = checkForTransformation.Data.RestaurantId, UserId = checkForTransformation.Data.UserId, TransformationId = checkForTransformation.Data.Id }, true);

            return new ServiceResponseModel<GetTransformationDto>()
            {
                Data = mapper.Map<GetTransformationDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
