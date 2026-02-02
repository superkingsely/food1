using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IParentItemRepository
    {
        Task<ServiceResponseModel<bool>> RemoveParentItem(ItemParentBody itemParent);

        Task<ServiceResponseModel<bool>> RemoveParentItems(List <ItemParentBody> parentItems);

    }
}