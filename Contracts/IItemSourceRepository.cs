using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemSourceRepository
    {
        Task<ServiceResponseModel<ItemSource>> AddItem(ItemSource item, bool trackChanges);
        Task<ServiceResponseModel<ItemSource>> AddMulti(List<ItemSource> items, bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemSources(List<ItemSource> sources);
        
    }
}
