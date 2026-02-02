using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IPackageRevenueCenterRepository
    {
        Task<ServiceResponseModel<PackageRevenueCenter>> AddToItem(PackageRevenueCenter item, bool trackChanges);
        IQueryable<PackageRevenueCenter> ListItems(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemovePackageRevenueCenters(List<PackageRevenueCenter> sources);
        
    }
}
