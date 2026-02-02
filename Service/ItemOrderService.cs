using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ItemOrderService : IItemOrderService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public ItemOrderService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<List<RefundItemDto>>> Refund(List<RefundItemDto> refundItems, string restaurantId, bool trackChanges)
        {
            List<ItemOrder> itemOrderList = new();

             foreach (var refundItem in refundItems)
            {
                var itemOrder = await _repositoryManager.ItemOrder.GetItemOrder(refundItem.ItemOrderId, trackChanges);
                if (itemOrder.Status == ResponseStatus.Success)
                {
                    var _itemOrder = mapper.Map<ItemOrder>(itemOrder);
                    _itemOrder.Id = Guid.NewGuid().ToString();
                    _itemOrder.Quantity = -1 * refundItem.Quantity;
                    _itemOrder.IsRefunded = true;
                    _itemOrder.Amount = -1 * refundItem.Quantity;
                    itemOrderList.Add(_itemOrder);
                

                    // if (stockControl)
                    // {
                    //     var primaryStoreLocation = await _repositoryManager.StoreLocation.ListStoreLocation(trackChanges)
                    //     .FirstOrDefaultAsync(c => c.IsPrimary && c.RestaurantId == restaurantId);
                    //     if(primaryStoreLocation == null)
                    //     {
                    //         return new ServiceResponseModel<List<RefundItemDto>>()
                    //         {
                    //             Status = ResponseStatus.Failed
                    //         };
                    //     }

                    //     var itemStoreLocation = await _repositoryManager.ItemStoreLocation.ListItemStoreLocation(trackChanges)
                    //     .FirstOrDefaultAsync(c => c.StoreLocationId == primaryStoreLocation.Id && c.ItemId == itemOrder.Data.ItemId);
                    //     if (itemStoreLocation is null)
                    //     {
                    //         var itemStoreLocationToAdd = new ItemStoreLocation()
                    //         {
                    //             AvailableQuantity = refundItem.Quantity,
                    //             StoreLocationId = primaryStoreLocation.Id, 
                    //             ItemId = itemOrder.Data.ItemId, 
                    //             UnitOfMeasurementId = _itemOrder.Item.UnitOfMeasurementId,
                    //             RestaurantId = restaurantId
                    //         };

                    //         var createResult = await _repositoryManager.ItemStoreLocation
                    //         .AddItemStoreLocation(itemStoreLocationToAdd, trackChanges);
                    //         if (createResult.Status == ResponseStatus.Success)
                    //         {
                    //             return new ServiceResponseModel<List<RefundItemDto>>()
                    //             {
                    //                 Status = ResponseStatus.Success
                    //             };
                    //         }
                    //         else
                    //         {
                    //             return new ServiceResponseModel<List<RefundItemDto>>()
                    //             {
                    //                 Status = ResponseStatus.Failed
                    //             };
                    //         }

                        
                    //     }
                    //     else
                    //     {
                    //         itemStoreLocation.AvailableQuantity += refundItem.Quantity;

                    //         var updateResult = await _repositoryManager.ItemStoreLocation.UpdateItemStoreLocation(itemStoreLocation, true);
                    //         if (updateResult.Status == ResponseStatus.Success)
                    //         {
                    //             return new ServiceResponseModel<List<RefundItemDto>>()
                    //             {
                    //                 Status = ResponseStatus.Success
                    //             };
                    //         }
                    //         else
                    //         {
                    //            return new ServiceResponseModel<List<RefundItemDto>>()
                    //             {
                    //                 Status = ResponseStatus.Failed
                    //             };
                    //         }

                    //     }
                    // }
                }
                else 
                {
                    return new ServiceResponseModel<List<RefundItemDto>>()
                    {
                        Message = "Order Item With Id {refundItem.ItemOrderId} Not Found",
                        Status = ResponseStatus.NotFound
                    };
                }
            }

                return new ServiceResponseModel<List<RefundItemDto>>()
                    {
                        Data = mapper.Map<List<RefundItemDto>>(itemOrderList),
                        //Message = "Order Item With Id {refundItem.ItemOrderId} Not Found",
                        Status = ResponseStatus.Success
                    };


        }
    }
}
