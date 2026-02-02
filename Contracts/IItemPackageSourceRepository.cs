using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemPackageSourceRepository
    {
        Task<ServiceResponseModel<ItemPackageSource>> AddMulti(List<ItemPackageSource> items, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemPackageSources(List<ItemPackageSource> sources);
        
    }
}
