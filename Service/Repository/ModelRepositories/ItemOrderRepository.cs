using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class ItemOrderRepository : RepositoryBase<ItemOrder>, IItemOrderRepository
    {
        public ItemOrderRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<ItemOrder>> AddItemOrder(ItemOrder order, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(order);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == order.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "Failed to create ItemOrder",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> AddMultiToOrder(string orderId, List<ItemOrder> order, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(order);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Data = await ListAll(trackChanges)
                    .Where(c => c.OrderId == orderId)
                    .Where( c => c.IsActive == true)
                    .OrderByDescending(c => c.DateCreated.Minute)
                    .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Item Orders Added Successfully "
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "Failed to add ItemOrders",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemOrder>> AddItemsToOrder(List<ItemOrder> order, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(order);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Item Orders Added Successfully "
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "Failed to add ItemOrders",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<ItemOrder>> GetItemOrder(string itemOrderId, bool trackChanges)
        {
            //var item = await FindByCondition(c => c.Id == itemId, trackChanges);
            var item = await ListAll(trackChanges)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.Order)
                .ThenInclude(c => c.Table)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == itemOrderId);
                

            if (item is null)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "Item not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Data = item,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrders(bool trackChanges)
        {
            var itemOrders = await ListAll(trackChanges)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.Order)
                .ThenInclude(c => c.Table)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemOrders
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersByOrder(string orderId, bool trackChanges)
        {
            var itemOrders = await ListAll(trackChanges)
                .Where(c => c.OrderId == orderId)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.Order)
                .ThenInclude(c => c.Table)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemOrders
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersPerDay(string restaurantId, bool trackChanges)
        {
            var itemOrders = await ListAll(trackChanges)
                .Where(c => c.DateCreated.Date == DateTime.Today)
                .Where(c => c.Order.RestaurantId == restaurantId)
                .Where(c => c.Order.IsVoid == false)
                .Where(c => c.Order.HasRefunds == false)
                .Where(c => c.Order.IsRefundOrder == false)
                .Where(c => c.Order.HasBeenRefunded == false)
                .OrderByDescending(c => c.DateCreated)
                .Include(c => c.Order)
                .ThenInclude(c => c.Table)
                .Include(c => c.Order)
                .ThenInclude(c => c.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement)
                .ToListAsync();

            if (itemOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemOrders
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersByPrepArea(string prepAreaId, bool trackChanges)
        {
            var itemOrders = await ListAll(trackChanges)
                .Where(c => c.DateCreated.Date == DateTime.Today)
                .Where(c => c.ItemPreparationAreaId == prepAreaId)
                .Where(c => c.Order.IsVoid == false)
                .Where(c => c.Order.HasRefunds == false)
                .Include(c => c.Order)
                .Include(c => c.Item.UnitOfMeasurement)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (itemOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemOrders
                };
            }
        }

        public async Task<ServiceResponseModel<List<ItemOrder>>> ItemOrderReport (string restaurantId, bool trackChanges)
        {
            var itemOrders = await ListAll(trackChanges)
                //.Where(c => c.DateCreated == DateTime.Today)
                .Where(c => c.Order.RestaurantId == restaurantId)
                .OrderByDescending(c => c.DateCreated)
                .Include(c => c.Item.UnitOfMeasurement)
                .ToListAsync();

            if (itemOrders.Count <= 0)
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<ItemOrder>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<ItemOrder>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = itemOrders
                };
            }
        }

        public IQueryable<ItemOrder> ListItems(bool trackChanges)
        {
            return ListAll(trackChanges)
            .Include(c => c.Order.Items)
            .Include(c => c.Code)
            .Include(c => c.Order.CreatedBy)
            .Include(c => c.Order.RevenueCenter)
            .Include(c => c.Order.VoidedBy);
        }


        public async Task<ServiceResponseModel<ItemOrder>> GetItemOrderByItem(string itemId, string itemPackageId, string itemParentId, string itemRecipeId, bool trackChanges)
        {
            var itemOrder = await FindByCondition(c => c.ItemId == itemId || c.ItemPackageId == itemPackageId || c.ItemParentId == itemParentId || c.ItemRecipeId == itemRecipeId, trackChanges);

            if (itemOrder is null)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "ItemOrder not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Data = itemOrder,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }
        public async Task<ServiceResponseModel<ItemOrder>> GetItemOrderByOrder(string orderId, bool trackChanges)
        {
            var itemOrder = await FindByCondition(c => c.OrderId ==orderId, trackChanges);

            if (itemOrder is null)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "ItemOrder not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Data = itemOrder,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemOrder(ItemOrder itemOrder)
        {
            if (!await Delete(itemOrder))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveItemOrders(List<ItemOrder> orders)
        {
            if (!await DeleteRange(orders))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Item Orders"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }


        }

        public async Task<ServiceResponseModel<ItemOrder>> UpdateItemOrder(ItemOrder newItemOrder, bool trackChanges)
        {
            await Update(newItemOrder);
            return await GetItemOrder(newItemOrder.Id,trackChanges);
        }

        public async Task<ServiceResponseModel<ItemOrder>> UpdateItemOrders(List<ItemOrder> newItemOrder, bool trackChanges)
        {
           var isAddedSuccessfully = await UpdateRange(newItemOrder);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                
                    Status = ResponseStatus.Success,
                    Message = "Item Orders Updated Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<ItemOrder>()
                {
                    Message = "Failed to Update",
                    Status = ResponseStatus.Failed
                };
            }
        }



        public IQueryable<ItemOrder> GetItems(bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.ItemClass)
                .Include(c => c.Item)
                .ThenInclude(c => c.RevenueCenters)
                .Include(c => c.Item.ItemClass)
                .Include(c => c.ItemPackage)
                .Include(c => c.ItemParent)
                .Include(c => c.ItemRecipe)
                .Include(c => c.Order)
                // .ThenInclude(c => c.Items)
                // .ThenInclude(c => c.Item)
                // .ThenInclude(c => c.ItemClass)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement)
                .Include(c => c.Order.RevenueCenter)
                .Include(c => c.Order.PaymentChannels)
                .Include(c => c.Order.Code)
                .Include(c => c.Order.PriceList)
                .Where(c => c.Order.IsPaid == true);


        }

        public IQueryable<ItemOrder> DeletedItems(bool trackChanges)
        {
            return ListAll(trackChanges)
                .Include(c => c.Item)
                .Include(c => c.Item.ItemClass)
                .Include(c => c.ItemPackage)
                .Include(c => c.ItemParent)
                .Include(c => c.ItemRecipe)
                .Include(c => c.Order)
                .ThenInclude(c => c.Items)
                .ThenInclude(c => c.Item)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.Order.CreatedBy)
                .Include(c => c.Item.UnitOfMeasurement);
                //.Where(c => c.Order.IsPaid == true);


        }
    }
}
