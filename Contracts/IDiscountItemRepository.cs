using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IDiscountItemRepository
    {
        IQueryable<DiscountItem> ListItems(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveDiscountItems(List<DiscountItem> components);
        
    }
}
