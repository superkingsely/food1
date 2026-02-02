using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemRevenueCenterRepository
    {
        Task<ServiceResponseModel<ItemRevenueCenter>> AddToItem(ItemRevenueCenter item, bool trackChanges);
        IQueryable<ItemRevenueCenter> ListItems(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemRevenueCenters(List<ItemRevenueCenter> sources);
        
    }
}
