using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemOrderRepository
    {
        Task<ServiceResponseModel<ItemOrder>> AddItemOrder(ItemOrder order, bool trackChanges);
        Task<ServiceResponseModel<ItemOrder>> AddItemsToOrder(List<ItemOrder> order, bool trackChanges);
        Task<ServiceResponseModel<List<ItemOrder>>> AddMultiToOrder(string orderId, List<ItemOrder> order, bool trackChanges);

        Task<ServiceResponseModel<ItemOrder>> GetItemOrder(string itemOrderId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrders(bool trackChanges);

        Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersPerDay(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersByOrder(string orderId, bool trackChanges);
        Task<ServiceResponseModel<List<ItemOrder>>> GetAllItemOrdersByPrepArea(string prepAreaId, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveItemOrder(ItemOrder itemOrder);
        Task<ServiceResponseModel<bool>> RemoveItemOrders(List<ItemOrder> orders);

        Task<ServiceResponseModel<ItemOrder>> GetItemOrderByOrder(string orderId, bool trackChanges);

        Task<ServiceResponseModel<ItemOrder>> UpdateItemOrder(ItemOrder newItemOrder, bool trackChanges);
        Task<ServiceResponseModel<ItemOrder>> UpdateItemOrders(List<ItemOrder> newItemOrder, bool trackChanges);

        Task<ServiceResponseModel<ItemOrder>> GetItemOrderByItem(string itemId, string itemPackageId, string itemParentId, string itemRecipeId, bool trackChanges);

        Task<ServiceResponseModel<List<ItemOrder>>> ItemOrderReport (string restaurantId, bool trackChanges);
        IQueryable<ItemOrder> ListItems(bool trackChanges);

        IQueryable<ItemOrder> GetItems(bool trackChanges);
        IQueryable<ItemOrder> DeletedItems(bool trackChanges);
    }
}
