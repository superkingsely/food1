using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemParentSourceRepository
    {
        Task<ServiceResponseModel<ItemParentSource>> AddMulti(List<ItemParentSource> items, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemParentSources(List<ItemParentSource> sources);
        
    }
}
