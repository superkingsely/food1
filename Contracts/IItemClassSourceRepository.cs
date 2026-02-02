using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemClassSourceRepository
    {
        Task<ServiceResponseModel<ItemClassSource>> AddMulti(List<ItemClassSource> items, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemClassSources(List<ItemClassSource> sources);
        
    }
}
