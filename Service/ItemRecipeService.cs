using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemRecipeService : IItemRecipeService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;
        public ItemRecipeService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetItemRecipeDtoV2>> AddItemRecipe(AddItemRecipeDtoV2 itemRecipeDto, bool trackChanges)
        {

            var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemRecipeDto.UnitOfMeasurementId, trackChanges);
            if (unitOfMeasurement.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemRecipeDtoV2>()
                {
                    Message = "Unit Of Measurement Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }


            var itemRecipeToAdd = new ItemRecipe()
            {
                Name = itemRecipeDto.Name.Trim(),
                //RevenueCenterId = itemRecipeDto.RevenueCenterId,
                ItemType = itemRecipeDto.ItemType,
                TaxId = itemRecipeDto.TaxId,
                RestaurantId = itemRecipeDto.RestaurantId,
                ItemGroup = itemRecipeDto.ItemGroup,
                ItemClassId = itemRecipeDto.ItemClassId,
                //ItemPreparationAreaId = itemRecipeDto.ItemPreparationAreaId,
                CostPrice = itemRecipeDto.CostPrice,
                SellingPrice = itemRecipeDto.SellingPrice,
                ImageUrl = itemRecipeDto.ImageUrl,
                UnitOfMeasurementId = itemRecipeDto.UnitOfMeasurementId,
                Unit = 1,
                //VendorId = itemRecipeDto.VendorId

            };

            if (itemRecipeToAdd.CostPrice < 0 ||itemRecipeToAdd.SellingPrice < 0)
            {
                return new ServiceResponseModel<GetItemRecipeDtoV2>()
                {
                    Message = "Prices cannot be less than 0",
                    Status = ResponseStatus.Failed
                };
            }

            var recipeItemsToAdd = new List<RecipeItem>();

            foreach (var item in itemRecipeDto.ItemsInRecipe)
            {
                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDtoV2>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                recipeItemsToAdd.Add(new RecipeItem()
                {
                    ItemId = existingItem.Data.Id,
                    ItemRecipeId = itemRecipeToAdd.Id,
                    Name = existingItem.Data.Name,
                    Quantity = item.Quantity,
                    UnitOfMeasurementId = existingItem.Data.UnitOfMeasurementId,
                    UnitOfMeasure = item.UnitOfMeasure,
                });

            }

            itemRecipeToAdd.ItemsInRecipe = recipeItemsToAdd;

            var ItemRecipeSourcesToAdd = new List<ItemRecipeSource>();

            foreach (var source in itemRecipeDto.Sources)
            {
                var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                if (existingSource.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDtoV2>()
                    {
                        Message = "Source Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                ItemRecipeSourcesToAdd.Add(new ItemRecipeSource()
                {
                    ItemRecipeId = itemRecipeToAdd.Id,   
                    SourceId = existingSource.Data.Id,
                   
                });

                
            }

            itemRecipeToAdd.Sources = ItemRecipeSourcesToAdd;

            var itemRevsToAdd = new List<RecipeRevenueCenter>();

            foreach (var revs in itemRecipeDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(revs.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDtoV2>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                itemRevsToAdd.Add(new RecipeRevenueCenter()
                {
                    ItemRecipeId = itemRecipeToAdd.Id,
                    RevenueCenterId = revenueCenter.Data.Id,
                    Price = revs.SellingPrice,

                });


            }

            itemRecipeToAdd.RevenueCenters = itemRevsToAdd;

            var itemPrepToAdd = new List<RecipeArea>();
            
            foreach (var prep in itemRecipeDto.PreparationAreas)
            {
                itemPrepToAdd.Add(new RecipeArea()
                {
                    ItemPreparationAreaId = prep.ItemPreparationAreaId,
                    ItemRecipeId = itemRecipeToAdd.Id

                });

            }

            itemRecipeToAdd.PreparationAreas = itemPrepToAdd;

            var itemCompsToAdd = new List<ItemRecipeComponent>();

            foreach (var comp in itemRecipeDto.RecipeComponents)
            {
                
                itemCompsToAdd.Add(new ItemRecipeComponent()
                {
                   ItemBody = new ItemRecipeComponentBody()
                   {
                       ItemId = comp.ItemId,
                       UnitOfMeasurementId = comp.UnitOfMeasurementId,
                       Unit = comp.Unit,
                       Quantity = comp.Quantity
                   }

                });

            }

            itemRecipeToAdd.Components = itemCompsToAdd;

            var createResult = await _repositoryManager.ItemRecipe
                .AddItemRecipe(itemRecipeToAdd, trackChanges);

            return new ServiceResponseModel<GetItemRecipeDtoV2>()
            {
                Data = mapper.Map<GetItemRecipeDtoV2>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        // public async Task<ServiceResponseModel<GetItemRecipeDto>> AddItemRecipeToRevs(AddItemRecipeDto itemRecipeDto, bool trackChanges)
        // {
        //     var recipesToAdd = new List<ItemRecipe>();

        //     var rev = await _repositoryManager.RevenueCenter.GetAllRevenueCentersByRestaurant(itemRecipeDto.RevenueCenterId, trackChanges);
            
        //     foreach (var center in rev.Data)
        //     {
        //         var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(center.Id, trackChanges);
        //         if (revenueCenter.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<GetItemRecipeDto>()
        //             {
        //                 Message = "Revenue Center Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }

        //         var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemRecipeDto.UnitOfMeasurementId, trackChanges);
        //         if (unitOfMeasurement.Status == ResponseStatus.NotFound)
        //         {
        //             return new ServiceResponseModel<GetItemRecipeDto>()
        //             {
        //                 Message = "Unit Of Measurement Does Not Exist",
        //                 Status = ResponseStatus.NotFound
        //             };
        //         }


        //         var itemRecipeToAdd = new ItemRecipe()
        //         {
        //             Name = itemRecipeDto.Name.Trim(),
        //             //RevenueCenterId = center.Id,
        //             ItemType = itemRecipeDto.ItemType,
        //             TaxId = itemRecipeDto.TaxId,
        //             RestaurantId = itemRecipeDto.RestaurantId,
        //             ItemGroup = itemRecipeDto.ItemGroup,
        //             ItemClassId = itemRecipeDto.ItemClassId,
        //             //ItemPreparationAreaId = itemRecipeDto.ItemPreparationAreaId,
        //             CostPrice = itemRecipeDto.CostPrice,
        //             SellingPrice = itemRecipeDto.SellingPrice,
        //             ImageUrl = itemRecipeDto.ImageUrl,
        //             UnitOfMeasurementId = itemRecipeDto.UnitOfMeasurementId,
        //             Unit = 1,
        //             //VendorId = itemRecipeDto.VendorId

        //         };

        //         if (itemRecipeToAdd.CostPrice < 0 ||itemRecipeToAdd.SellingPrice < 0)
        //         {
        //             return new ServiceResponseModel<GetItemRecipeDto>()
        //             {
        //                 Message = "Prices cannot be less than 0",
        //                 Status = ResponseStatus.Failed
        //             };
        //         }

        //         var recipeItemsToAdd = new List<RecipeItem>();

        //         foreach (var item in itemRecipeDto.ItemsInRecipe)
        //         {
        //             var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

        //             if (existingItem.Status == ResponseStatus.NotFound)
        //             {
        //                 return new ServiceResponseModel<GetItemRecipeDto>()
        //                 {
        //                     Message = "Item Does Not Exist",
        //                     Status = ResponseStatus.NotFound
        //                 };
        //             }

        //             recipeItemsToAdd.Add(new RecipeItem()
        //             {
        //                 ItemId = existingItem.Data.Id,
        //                 ItemRecipeId = itemRecipeToAdd.Id,
        //                 Name = existingItem.Data.Name,
        //                 Quantity = item.Quantity,
        //                 UnitOfMeasurementId = existingItem.Data.UnitOfMeasurementId,
        //                 UnitOfMeasure = item.UnitOfMeasure,
        //             });

        //         }

        //         itemRecipeToAdd.ItemsInRecipe = recipeItemsToAdd;

        //         var ItemRecipeSourcesToAdd = new List<ItemRecipeSource>();

        //         foreach (var source in itemRecipeDto.Sources)
        //         {
        //             var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

        //             if (existingSource.Status == ResponseStatus.NotFound)
        //             {
        //                 return new ServiceResponseModel<GetItemRecipeDto>()
        //                 {
        //                     Message = "Source Does Not Exist",
        //                     Status = ResponseStatus.NotFound
        //                 };
        //             }

        //             ItemRecipeSourcesToAdd.Add(new ItemRecipeSource()
        //             {
        //                 ItemRecipeId = itemRecipeToAdd.Id,   
        //                 SourceId = existingSource.Data.Id,
                    
        //             });

                    
        //         }

        //         itemRecipeToAdd.Sources = ItemRecipeSourcesToAdd;

        //         recipesToAdd.Add(itemRecipeToAdd);

        //     }
            

        //     var createResult = await _repositoryManager.ItemRecipe
        //         .AddMultipleItems(recipesToAdd, trackChanges);

        //     return new ServiceResponseModel<GetItemRecipeDto>()
        //     {
        //         Data = mapper.Map<GetItemRecipeDto>(createResult.Data),
        //         Message = createResult.Message,
        //         Status = createResult.Status
        //     };
        // }

        public async Task<ServiceResponseModel<GetItemRecipeDto>> AddMultipleItemRecipe(List<AddItemRecipeDto> itemRecipeDto, bool trackChanges)
        {
            var recipesToAdd = new List<ItemRecipe>();

            foreach(var itemRecipe in itemRecipeDto)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(itemRecipe.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDto>()
                    {
                        Message = "Revenue Center Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                var unitOfMeasurement = await _repositoryManager.UnitOfMeasurement.GetUnitOfMeasurement(itemRecipe.UnitOfMeasurementId, trackChanges);
                if (unitOfMeasurement.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDto>()
                    {
                        Message = "Unit Of Measurement Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }


                var itemRecipeToAdd = new ItemRecipe()
                {
                    Name = itemRecipe.Name.Trim(),
                    //RevenueCenterId = itemRecipe.RevenueCenterId,
                    ItemType = itemRecipe.ItemType,
                    TaxId = itemRecipe.TaxId,
                    RestaurantId = itemRecipe.RestaurantId,
                    ItemGroup = itemRecipe.ItemGroup,
                    ItemClassId = itemRecipe.ItemClassId,
                    //ItemPreparationAreaId = itemRecipe.ItemPreparationAreaId,
                    CostPrice = itemRecipe.CostPrice,
                    SellingPrice = itemRecipe.SellingPrice,
                    ImageUrl = itemRecipe.ImageUrl,
                    UnitOfMeasurementId = itemRecipe.UnitOfMeasurementId,
                    Unit = 1,
                    //VendorId = itemRecipeDto.VendorId

                };

                if (itemRecipeToAdd.CostPrice < 0 ||itemRecipeToAdd.SellingPrice < 0)
                {
                    return new ServiceResponseModel<GetItemRecipeDto>()
                    {
                        Message = "Prices cannot be less than 0",
                        Status = ResponseStatus.Failed
                    };
                }

                var recipeItemsToAdd = new List<RecipeItem>();

                foreach (var item in itemRecipe.ItemsInRecipe)
                {
                    var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, trackChanges);

                    if (existingItem.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemRecipeDto>()
                        {
                            Message = "Item Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    recipeItemsToAdd.Add(new RecipeItem()
                    {
                        ItemId = existingItem.Data.Id,
                        ItemRecipeId = itemRecipeToAdd.Id,
                        Name = existingItem.Data.Name,
                        Quantity = item.Quantity,
                        UnitOfMeasurementId = existingItem.Data.UnitOfMeasurementId,
                        UnitOfMeasure = item.UnitOfMeasure,
                    });

                }

                itemRecipeToAdd.ItemsInRecipe = recipeItemsToAdd;

                var ItemRecipeSourcesToAdd = new List<ItemRecipeSource>();

                foreach (var source in itemRecipe.Sources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, trackChanges);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemRecipeDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    ItemRecipeSourcesToAdd.Add(new ItemRecipeSource()
                    {
                        ItemRecipeId = itemRecipeToAdd.Id,   
                        SourceId = existingSource.Data.Id,
                    
                    });

                    
                }

                itemRecipeToAdd.Sources = ItemRecipeSourcesToAdd;

                recipesToAdd.Add(itemRecipeToAdd);


            }
            
            var createResult = await _repositoryManager.ItemRecipe
                .AddMultipleItems(recipesToAdd, trackChanges);

            return new ServiceResponseModel<GetItemRecipeDto>()
            {
                //Data = mapper.Map<GetItemRecipeDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }


        public async Task<ServiceResponseModel<GetItemRecipeDto>> AddItemToRecipe(string itemRecipeId, List<AddRecipeItemDto> model, bool trackChanges)
        {
            var existingRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, true);
            if (existingRecipe.Status == ResponseStatus.Failed)
            {
                return new ServiceResponseModel<GetItemRecipeDto>()
                {
                    Message = "Item Recipe Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            

            var itemstoDelete = await _repositoryManager.RecipeItem.RemoveRecipeItems(existingRecipe.Data.ItemsInRecipe);

            var recipeItems = new List<RecipeItem>();

            foreach (var item in model)
            {

                var existingItem = await _repositoryManager.Item.GetItem(item.ItemId, true);

                if (existingItem.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetItemRecipeDto>()
                    {
                        Message = "Item Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                recipeItems.Add(new RecipeItem()
                {
                    ItemId = existingItem.Data.Id,
                    ItemRecipeId = existingRecipe.Data.Id,
                    Name = existingItem.Data.Name,
                    Quantity = item.Quantity,
                    UnitOfMeasurementId = existingItem.Data.UnitOfMeasurementId,
                    UnitOfMeasure = item.UnitOfMeasure
                });

            }

            existingRecipe.Data.ItemsInRecipe = recipeItems;

            var updateResult = await _repositoryManager.ItemRecipe.UpdateItemRecipe(existingRecipe.Data, true);


            return new ServiceResponseModel<GetItemRecipeDto>()
            {
                Data = mapper.Map<GetItemRecipeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };

        }

        public async Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllRecipes()
        {
            var itemRecipe = await _repositoryManager.ItemRecipe
                .GetAllItemRecipe(false);

            return new ServiceResponseModel<List<GetItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetItemRecipeDto>>(itemRecipe.Data),
                Message = itemRecipe.Message,
                Status = itemRecipe.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemRecipeDto>>> GetAllItemRecipesByRestaurant(string restaurantId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemRecipe
                .GetAllItemRecipeByRestaurant(restaurantId, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemRecipeDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetOfficeItemRecipeDto>>> GetAllItemRecipesByRevCenter(string restaurantId,string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemRecipe
                .GetAllItemRecipeByRevCenter(restaurantId,revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetOfficeItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetOfficeItemRecipeDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }
        public async Task<ServiceResponseModel<List<GetSimplifiedItemRecipeDto>>> POSGetAllItemRecipesByRevCenter(string restaurantId,string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemRecipe
                .GetAllItemRecipeByRevCenter(restaurantId,revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetSimplifiedItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetSimplifiedItemRecipeDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllItemRecipesByItemClass(string itemClassId, string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemRecipe
                .GetAllItemRecipesByItemClass(itemClassId, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetItemRecipeDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetItemRecipeDto>>> GetAllItemRecipesByItemGroup(string itemGroup, string revenueCenterId, bool trackChanges)
        {
            var items = await _repositoryManager.ItemRecipe
                .GetAllItemRecipesByItemGroup(itemGroup, revenueCenterId, trackChanges);

            return new ServiceResponseModel<List<GetItemRecipeDto>>()
            {
                Data = mapper.Map<List<GetItemRecipeDto>>(items.Data),
                Message = items.Message,
                Status = items.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemRecipeDtoV2>> GetItemRecipe(string itemRecipeId, bool trackChanges)
        {
            var result = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, trackChanges);

            return new ServiceResponseModel<GetItemRecipeDtoV2>()
            {
                Data = mapper.Map<GetItemRecipeDtoV2>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemRecipe(string itemRecipeId)
        {
            var checkForItemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, true);

            if (checkForItemRecipe.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "ItemRecipe not found",
                    Status = ResponseStatus.NotFound
                };
            }

            var deleteResult = await _repositoryManager.ItemRecipe.RemoveItemRecipe(checkForItemRecipe.Data);

            return new ServiceResponseModel<bool>()
            {
                Data = deleteResult.Data,
                Message = deleteResult.Message,
                Status = deleteResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemRecipeDto>> ToggleItemRecipe(string itemRecipeId)
        {
            var checkForItemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, true);

            if (checkForItemRecipe.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemRecipeDto>()
                {
                    Message = "ItemRecipe not found",
                    Status = ResponseStatus.NotFound
                };
            }


            checkForItemRecipe.Data.IsActive = !checkForItemRecipe.Data.IsActive;
            var updateResult = await _repositoryManager.ItemRecipe.UpdateItemRecipe(checkForItemRecipe.Data, true);

            return new ServiceResponseModel<GetItemRecipeDto>()
            {
                Data = mapper.Map<GetItemRecipeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetItemRecipeDto>> UpdateItemRecipe(string itemRecipeId, UpdateItemRecipeDto model)
        {
            var checkForItemRecipe = await _repositoryManager.ItemRecipe.GetItemRecipe(itemRecipeId, true);

            if (checkForItemRecipe.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetItemRecipeDto>()
                {
                    Message = "ItemRecipe does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForItemRecipe.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForItemRecipe.Data.Name : model.Name;
            checkForItemRecipe.Data.SellingPrice = model.SellingPrice;
            checkForItemRecipe.Data.CostPrice = model.CostPrice;
            checkForItemRecipe.Data.ItemClassId = model.ItemClassId;
            checkForItemRecipe.Data.ItemType = model.ItemType;
            //checkForItemRecipe.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForItemRecipe.Data.RevenueCenterId : model.RevenueCenterId;

            var sourcesToDelete = await _repositoryManager.ItemRecipeSource.RemoveItemRecipeSources(checkForItemRecipe.Data.Sources);

                var sourcesToAdd = new List<ItemRecipeSource>();

                foreach(var source in model.Sources)
                {
                    var existingSource = await _repositoryManager.Source.GetSource(source.SourceId, true);

                    if (existingSource.Status == ResponseStatus.NotFound)
                    {
                        return new ServiceResponseModel<GetItemRecipeDto>()
                        {
                            Message = "Source Does Not Exist",
                            Status = ResponseStatus.NotFound
                        };
                    }

                    sourcesToAdd.Add(new ItemRecipeSource()
                    {
                        ItemRecipeId = itemRecipeId,   
                        SourceId = existingSource.Data.Id,
                    
                    });

                }
                checkForItemRecipe.Data.Sources = sourcesToAdd;

            var updateResult = await _repositoryManager.ItemRecipe.UpdateItemRecipe(checkForItemRecipe.Data, true);


            return new ServiceResponseModel<GetItemRecipeDto>()
            {
                Data = mapper.Map<GetItemRecipeDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
