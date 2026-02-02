using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IParentRevenueCenterRepository
    {
        Task<ServiceResponseModel<ParentRevenueCenter>> AddToItem(ParentRevenueCenter item, bool trackChanges);
        IQueryable<ParentRevenueCenter> ListItems(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveParentRevenueCenters(List<ParentRevenueCenter> sources);
        
    }
}
