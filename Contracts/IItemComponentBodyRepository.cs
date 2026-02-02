using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IItemComponentBodyRepository
    {
        Task<ServiceResponseModel<ItemComponentBody>> UpdateItemComponentBody(ItemComponentBody newItemComponentBody, bool trackChanges);
        Task<ServiceResponseModel<ItemComponentBody>> GetItemComponentBody(string itemComponentBodyId, bool trackChanges);
        Task<ServiceResponseModel<ItemComponentBody>> Updatecomps(List<ItemComponentBody> newItem, bool trackChanges);
        IQueryable<ItemComponentBody> ListItems(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveItemComponentBodys(List<ItemComponentBody> components);
        
    }
}
